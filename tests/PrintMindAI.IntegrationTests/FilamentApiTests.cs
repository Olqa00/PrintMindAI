using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PrintMindAI.Api.Contracts.Filaments;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Filaments;
using PrintMindAI.Application.Filaments.Queries.GetSpoolById;
using PrintMindAI.Application.Filaments.Queries.GetSpools;
using PrintMindAI.Domain.Filaments;
using PrintMindAI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace PrintMindAI.IntegrationTests;

[TestClass]
[TestCategory("Docker")]
public sealed class FilamentApiTests
{
    private const string Url = "/api/v1/filaments";

    private static readonly CreateSpoolRequest Input =
        new(new SpoolMetadata("Maker", "PLA", "Mint", PurchasePrice: 15.75m, ColorHex: "#aabbcc"), 750, 150);

    private readonly RecordingLoggerProvider logs = new();
    private readonly PostgreSqlContainer postgres = new PostgreSqlBuilder("postgres:18.7").Build();
    private HttpClient client = null!;
    private WebApplicationFactory<Program> factory = null!;

    [TestInitialize]
    public async Task Initialize()
    {
        await postgres.StartAsync();
        var connection = postgres.GetConnectionString();
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:PrintMind", connection)
                .ConfigureLogging(logging => logging.AddProvider(logs)));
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
    public async Task ArchiveRetryDoesNotPersistOrLogAnotherMutation()
    {
        // Arrange
        using var created = await client.PostAsJsonAsync(Url, Input);
        var uri = created.Headers.Location! + "/archive";
        using var first = await client.PostAsync(uri, null);
        first.EnsureSuccessStatusCode();

        // Act
        using var retry = await client.PostAsync(uri, null);

        // Assert
        Assert.AreEqual(HttpStatusCode.NoContent, retry.StatusCode);
        var trace = retry.Headers.GetValues("X-Trace-Id").Single();
        var entries = logs.Entries.Where(entry => entry.TraceId == trace).ToArray();
        Assert.IsTrue(entries.Any(entry => entry.Message.StartsWith("HTTP POST", StringComparison.Ordinal)));
        Assert.IsFalse(entries.Any(entry => entry.Message.StartsWith("Archived spool", StringComparison.Ordinal)
            || entry.Message.Contains("entries for spool operation", StringComparison.Ordinal)));
    }

    [TestMethod]
    public async Task CreateCorrelatesPersistenceAndBusinessLogsWithoutMetadata()
    {
        // Arrange
        const string marker = "private-spool-name";
        var input = Input with { Details = Input.Details with { Manufacturer = marker } };

        // Act
        using var created = await client.PostAsJsonAsync(Url, input);

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, created.StatusCode);
        var traceId = created.Headers.GetValues("X-Trace-Id").Single();
        var messages = logs.Entries.Where(entry => entry.TraceId == traceId).Select(entry => entry.Message).ToArray();
        Assert.IsTrue(messages.Any(message => message.Contains("entries for spool operation", StringComparison.Ordinal)));
        Assert.IsTrue(messages.Any(message => message.StartsWith("Created spool", StringComparison.Ordinal)));
        Assert.IsTrue(messages.Any(message => message.StartsWith("HTTP POST", StringComparison.Ordinal)));
        Assert.IsFalse(messages.Any(message => message.Contains(marker, StringComparison.Ordinal)));
    }

    [TestMethod]
    public async Task ForeignStockIsInvisibleInTotalsAndCannotBeChanged()
    {
        // Arrange
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        var other = new FilamentSpool(Guid.NewGuid(), 500, 300, Input.Details.ToDomain());
        db.FilamentSpools.Add(other);
        await db.SaveChangesAsync();
        client.DefaultRequestHeaders.Add("X-Owner-Id", other.OwnerId.ToString());
        var uri = $"{Url}/{other.Id}";

        // Act
        var list = await client.GetFromJsonAsync<SpoolList>(Url);

        // Assert
        Assert.IsEmpty(list!.Items);
        Assert.AreEqual(0m, list.RemainingGrams);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.GetAsync(uri)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound,
            (await client.PutAsJsonAsync(uri + "/details", Input.Details)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.PostAsync(uri + "/archive", null)).StatusCode);
    }

    [TestMethod]
    public async Task IdenticalSpoolsRemainIndependentThroughEditAndArchive()
    {
        // Arrange
        var input = Input;

        // Act
        using var created = await client.PostAsJsonAsync(Url, input);

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, created.StatusCode);
        var uri = created.Headers.Location!;
        var first = await client.GetFromJsonAsync<SpoolResponse>(uri);
        Assert.IsNotNull(first);
        Assert.AreEqual(750m, first.InitialWeightGrams);
        Assert.AreEqual(150m, first.RemainingWeightGrams);
        Assert.AreEqual(21m, first.CostPerKilogram);
        Assert.AreEqual("#AABBCC", first.Details.ColorHex);
        Assert.AreEqual(150m, first.Details.LowStockThresholdGrams);
        using var second = await client.PostAsJsonAsync(Url, Input with { RemainingWeightGrams = 0 });
        Assert.AreNotEqual(uri, second.Headers.Location);
        var list = await client.GetFromJsonAsync<SpoolList>(Url);
        Assert.IsNotNull(list);
        Assert.HasCount(2, list.Items);
        Assert.AreEqual(150m, list.RemainingGrams);
        Assert.AreEqual(1, list.LowCount);
        Assert.AreEqual(1, list.EmptyCount);

        // Act
        var edit = Input.Details with
        {
            Currency = "USD",
            PurchasePrice = null,
            LowStockThresholdGrams = 10,
            StorageLocation = "Shelf 2",
            OpenedAt = new DateOnly(2026, 1, 1),
            ColorHex = "#AABBCC"
        };
        using var result = await client.PutAsJsonAsync(uri + "/details", edit);

        // Assert
        result.EnsureSuccessStatusCode();
        var updated = await client.GetFromJsonAsync<SpoolResponse>(uri);
        Assert.IsNotNull(updated);
        Assert.AreEqual(edit, updated.Details);
        Assert.AreEqual("available", updated.Stock);
        Assert.IsNull(updated.CostPerKilogram);
        Assert.AreEqual(first.RemainingWeightGrams, updated.RemainingWeightGrams);

        // Act
        using var archive = await client.PostAsync(uri + "/archive", null);

        // Assert
        Assert.AreEqual(HttpStatusCode.NoContent, archive.StatusCode);
        Assert.AreEqual(HttpStatusCode.Conflict, (await client.PutAsJsonAsync(uri + "/details", edit)).StatusCode);
        var archived = await client.GetFromJsonAsync<SpoolList>(Url + "?archived=true");
        Assert.AreEqual(first.Id, archived!.Items.Single().Id);
        Assert.AreEqual(1, (await client.GetFromJsonAsync<SpoolList>(Url))!.EmptyCount);
    }

    [TestMethod]
    public async Task QueriesReturnConsistentViewsWithoutTrackingEntities()
    {
        // Arrange
        using var created = await client.PostAsJsonAsync(Url, Input);
        created.EnsureSuccessStatusCode();
        var spool = await created.Content.ReadFromJsonAsync<SpoolResponse>();
        await using var scope = factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<PrintMindDbContext>();
        var get = services.GetRequiredService<IQueryHandler<GetSpoolByIdQuery, SpoolView?>>();
        var list = services.GetRequiredService<IQueryHandler<GetSpoolsQuery, SpoolInventory>>();

        // Act
        var detail = await get.HandleAsync(new GetSpoolByIdQuery(spool!.Id), CancellationToken.None);
        var inventory = await list.HandleAsync(new GetSpoolsQuery(false), CancellationToken.None);

        // Assert
        Assert.AreEqual(detail, inventory.Items.Single());
        Assert.AreEqual(spool.Id, detail!.Id);
        Assert.IsEmpty(db.ChangeTracker.Entries<FilamentSpool>().ToArray());
    }

    [TestMethod]
    public async Task RejectsInvalidPricingAndUntrackedInventoryChanges()
    {
        // Arrange
        var requests = new[]
        {
            Input with { RemainingWeightGrams = null },
            Input with { RemainingWeightGrams = 751 }, Input with { RemainingWeightGrams = -1 },
            Input with { Details = Input.Details with { Currency = "XYZ" } },
            Input with { Details = Input.Details with { PurchasePrice = -1 } }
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
        var injected = new
        { Input.Details, Input.InitialWeightGrams, Input.RemainingWeightGrams, ownerId = Guid.NewGuid() };

        // Act
        using var rejected = await client.PostAsJsonAsync(Url, injected);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, rejected.StatusCode);

        // Arrange
        using var created = await client.PostAsJsonAsync(Url, Input);
        var uri = created.Headers.Location!;
        var change = new
        {
            Input.Details.Manufacturer,
            Input.Details.MaterialType,
            Input.Details.ColorName,
            remainingWeightGrams = 0
        };

        // Act
        using var updated = await client.PutAsJsonAsync(uri + "/details", change);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, updated.StatusCode);
    }
}
