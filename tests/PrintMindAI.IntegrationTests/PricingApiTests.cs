using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Api.Contracts.Pricing;
using PrintMindAI.Api.Contracts.Printers;
using PrintMindAI.Domain.Pricing;
using PrintMindAI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace PrintMindAI.IntegrationTests;

[TestClass]
[TestCategory("Docker")]
public sealed class PricingApiTests
{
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

    private const string Url = "/api/v1/cost-estimates";
    private static readonly CostInput Input = new("PLN", 1, 60, [new(100, 1000, 60, "PLN")],
        100, 1, 2, 0, null, 0, 0, "Markup", 0);

    [TestMethod]
    public async Task HistoryKeepsOriginalPricesAndSkipsPreviews()
    {
        // Arrange
        (await client.PostAsJsonAsync(Url + "/preview", Input)).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync(Url, Input)).EnsureSuccessStatusCode();

        // Act
        (await client.PostAsJsonAsync(Url, Input with { Tariff = null })).EnsureSuccessStatusCode();
        var rows = await client.GetFromJsonAsync<SnapshotResponse[]>(Url);

        // Assert
        Assert.HasCount(2, rows!);
        Assert.IsNull(rows![0].Result.Sale);
        Assert.AreEqual(8.10m, rows[1].Result.Sale);
        Assert.AreEqual(1m, rows[1].Input.Tariff);
    }

    [TestMethod]
    public async Task InvalidAndUnknownSourcesDoNotWrite()
    {
        // Arrange
        var invalid = Input with { Method = "Margin", Percent = 100 };

        // Act
        var bad = await client.PostAsJsonAsync(Url, invalid);
        var unknown = await client.PostAsJsonAsync(Url, Input with { JobId = Guid.NewGuid() });

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, bad.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.IsEmpty((await client.GetFromJsonAsync<SnapshotResponse[]>(Url))!);
    }

    [TestMethod]
    public async Task RatesSeparatePrinterWearAndGlobalDefaults()
    {
        // Arrange
        var printer = await client.PostAsJsonAsync("/api/v1/printers",
            new CreatePrinterRequest("Desk", "Maker", "Test", new VolumeDto(10, 20, 30), 42.5m));
        var id = Guid.Parse(printer.Headers.Location!.ToString().Split('/').Last());
        var settings = new PricingSettingsRequest("EUR", id, 1, 25, 3);

        // Act
        (await client.PutAsJsonAsync(Url + "/settings", settings)).EnsureSuccessStatusCode();
        (await client.PutAsJsonAsync(Url + "/settings", settings with { Tariff = 2 })).EnsureSuccessStatusCode();
        var rows = await client.GetFromJsonAsync<PricingSettingsRequest[]>(Url + "/settings");

        // Assert
        Assert.HasCount(2, rows!);
        Assert.AreEqual(2m, rows!.Single(r => r.PrinterId == null).Tariff);
        Assert.AreEqual(3m, rows!.Single(r => r.PrinterId == id).WearRate);
    }
}
