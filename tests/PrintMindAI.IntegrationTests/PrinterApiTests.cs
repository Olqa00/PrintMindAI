using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Api.Contracts.Printers;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Printers;
using PrintMindAI.Application.Printers.Queries.GetPrinterById;
using PrintMindAI.Application.Printers.Queries.GetPrinters;
using PrintMindAI.Domain.Printers;
using PrintMindAI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace PrintMindAI.IntegrationTests;

[TestClass]
[TestCategory("Docker")]
public sealed class PrinterApiTests
{
    private const string Url = "/api/v1/printers";
    private static readonly CreatePrinterRequest Input = new("Desk", "Maker", "Test", new VolumeDto(10, 20, 30), 42.5m);
    private readonly PostgreSqlContainer postgres = new PostgreSqlBuilder("postgres:18.7").Build();
    private HttpClient client = null!;
    private WebApplicationFactory<Program> factory = null!;

    [TestInitialize]
    public async Task Initialize()
    {
        await postgres.StartAsync();
        var connection = postgres.GetConnectionString();
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:PrintMind", connection));
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        Assert.IsTrue(connection == db.Database.GetConnectionString(), "Unexpected test database.");
        await db.Database.MigrateAsync();
        client = factory.CreateClient();
    }

    [TestCleanup]
    public async Task Cleanup()
    {
        client?.Dispose();
        if (factory is not null)
        {
            await factory.DisposeAsync();
        }

        await postgres.DisposeAsync();
    }

    [TestMethod]
    public async Task CreateEditAndArchivePreservesHistoricalDetails()
    {
        // Arrange
        var input = Input;

        // Act
        using var created = await client.PostAsJsonAsync(Url, input);

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, created.StatusCode);
        var uri = created.Headers.Location!;
        var printer = await client.GetFromJsonAsync<PrinterResponse>(uri);
        Assert.IsNotNull(printer);
        Assert.AreEqual(Input.BuildVolume, printer.BuildVolume);
        Assert.HasCount(1, (await client.GetFromJsonAsync<PrinterResponse[]>(Url))!);

        // Act
        using var edit =
            await client.PatchAsJsonAsync(uri, new { name = "Office", buildVolume = new VolumeDto(2, 3, 4) });

        // Assert
        edit.EnsureSuccessStatusCode();
        Assert.AreEqual(42.5m, (await edit.Content.ReadFromJsonAsync<PrinterResponse>())!.DefaultPowerWatts);

        // Act
        using var clear = await client.PatchAsJsonAsync(uri, new { defaultPowerWatts = (decimal?)null });

        // Assert
        clear.EnsureSuccessStatusCode();

        for (var i = 0; i < 2; i++)
        {
            Assert.AreEqual(HttpStatusCode.NoContent, (await client.PostAsync(uri + "/archive", null)).StatusCode);
        }

        Assert.IsEmpty((await client.GetFromJsonAsync<PrinterResponse[]>(Url))!);
        var archived = (await client.GetFromJsonAsync<PrinterResponse[]>(Url + "?archived=true"))!.Single();
        Assert.AreEqual(printer.Id, archived.Id);
        Assert.AreEqual("Office", archived.Name);
        Assert.AreEqual(4m, archived.BuildVolume.HeightMm);
        Assert.IsNull(archived.DefaultPowerWatts);
        Assert.IsNotNull(archived.ArchivedAtUtc);
        Assert.AreEqual(archived, await client.GetFromJsonAsync<PrinterResponse>(uri));
        Assert.AreEqual(HttpStatusCode.Conflict, (await client.PatchAsJsonAsync(uri, new { name = "New" })).StatusCode);
    }

    [TestMethod]
    public async Task ForeignPrinterIsInvisibleAndCannotBeChanged()
    {
        // Arrange
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        var other = new Printer(Guid.NewGuid(), "Other", "Test", "Test", new BuildVolume(1, 2, 3), null);
        db.Printers.Add(other);
        await db.SaveChangesAsync();
        var uri = $"{Url}/{other.Id}";
        client.DefaultRequestHeaders.Add("X-Owner-Id", other.OwnerId.ToString());

        // Act
        var list = await client.GetFromJsonAsync<PrinterResponse[]>(Url);

        // Assert
        Assert.IsEmpty(list!);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.GetAsync(uri)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound,
            (await client.PatchAsJsonAsync(uri, new { name = "Test" })).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.PostAsync(uri + "/archive", null)).StatusCode);
        await db.Entry(other).ReloadAsync();
        Assert.AreEqual("Other", other.Name);
        Assert.IsFalse(other.IsArchived);
    }

    [TestMethod]
    public async Task QueriesReturnUntrackedViewsAndArchiveRetryPreservesTimestamp()
    {
        // Arrange
        using var created = await client.PostAsJsonAsync(Url, Input);
        created.EnsureSuccessStatusCode();
        var uri = created.Headers.Location!;
        var item = await created.Content.ReadFromJsonAsync<PrinterResponse>();
        await using var scope = factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<PrintMindDbContext>();
        var get = services.GetRequiredService<IQueryHandler<GetPrinterByIdQuery, PrinterView?>>();
        var list = services.GetRequiredService<IQueryHandler<GetPrintersQuery, IReadOnlyList<PrinterView>>>();

        // Act
        var detail = await get.HandleAsync(new GetPrinterByIdQuery(item!.Id), CancellationToken.None);
        var items = await list.HandleAsync(new GetPrintersQuery(false), CancellationToken.None);

        // Assert
        Assert.AreEqual(item.Id, detail!.Id);
        Assert.AreEqual(item.Id, items.Single().Id);
        Assert.AreEqual(detail, items.Single());
        Assert.IsEmpty(db.ChangeTracker.Entries().ToArray());

        // Act
        using var first = await client.PostAsync(uri + "/archive", null);
        var archived = await client.GetFromJsonAsync<PrinterResponse>(uri);
        using var retry = await client.PostAsync(uri + "/archive", null);
        var current = await client.GetFromJsonAsync<PrinterResponse>(uri);

        // Assert
        Assert.AreEqual(HttpStatusCode.NoContent, first.StatusCode);
        Assert.AreEqual(HttpStatusCode.NoContent, retry.StatusCode);
        Assert.IsNotNull(archived!.ArchivedAtUtc);
        Assert.AreEqual(archived.ArchivedAtUtc, current!.ArchivedAtUtc);
    }

    [TestMethod]
    public async Task RejectsInvalidInputAndOwnerInjection()
    {
        // Arrange
        var requests = new[]
        {
            Input with { Name = " " }, Input with { Manufacturer = "" },
            Input with { Model = "" }, Input with { DefaultPowerWatts = 0 },
            Input with { BuildVolume = new VolumeDto(-1, 1, 1) }
        };
        foreach (var request in requests)
        {
            // Act
            using var response = await client.PostAsJsonAsync(Url, request);

            // Assert
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.AreEqual("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }

        // Arrange
        var injected = new { Input.Name, Input.Manufacturer, Input.Model, Input.BuildVolume, ownerId = Guid.NewGuid() };

        // Act
        using var rejected = await client.PostAsJsonAsync(Url, injected);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, rejected.StatusCode);
        Assert.IsEmpty((await client.GetFromJsonAsync<PrinterResponse[]>(Url))!);

        // Arrange
        using var created = await client.PostAsJsonAsync(Url, Input);
        var uri = created.Headers.Location!;
        foreach (var change in new object[]
                 {
                     new { ownerId = Guid.NewGuid() }, new { name = (string?)null },
                     new { defaultPowerWatts = -1 }, new { name = " " }, new { }
                 })
        {
            // Act
            using var updated = await client.PatchAsJsonAsync(uri, change);

            // Assert
            Assert.AreEqual(HttpStatusCode.BadRequest, updated.StatusCode);
        }
    }
}
