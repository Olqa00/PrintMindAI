using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Api.Contracts.Dashboard;
using PrintMindAI.Api.Contracts.Filaments;
using PrintMindAI.Api.Contracts.Jobs;
using PrintMindAI.Api.Contracts.Printers;
using PrintMindAI.Api.Contracts.Projects;
using PrintMindAI.Domain.Pricing;
using PrintMindAI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace PrintMindAI.IntegrationTests;

[TestClass]
[TestCategory("Docker")]
public sealed class JobApiTests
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

    [TestMethod]
    public async Task CompetingJobsCannotOverdrawStock()
    {
        // Arrange
        var spool = await Spool();
        var a = await Start(spool);
        var b = await Start(spool);

        // Act
        var responses = await Task.WhenAll(Finish(a, spool), Finish(b, spool));

        // Assert
        Assert.AreEqual(1, responses.Count(r => r.StatusCode == HttpStatusCode.OK));
        Assert.AreEqual(1, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.AreEqual(40m, (await History(spool)).Single().BalanceGrams);
    }

    [TestMethod]
    public async Task ConcurrentRetryRecordsOnlyOneFailurePerSpool()
    {
        // Arrange
        var first = await Spool();
        var second = await Spool();
        var job = await Start(first, second);

        // Act
        var responses = await Task.WhenAll(Finish(job, first, second), Finish(job, first, second));

        // Assert
        Assert.IsTrue(responses.All(r => r.IsSuccessStatusCode));
        Assert.AreEqual("Failed", (await History(first)).Single().Reason);
        Assert.AreEqual(40m, (await History(second)).Single().BalanceGrams);
    }

    [TestMethod]
    public async Task DashboardCountsOneCompleteActualPriceAndIgnoresForeignSnapshots()
    {
        // Arrange
        const string url = "/api/v1/dashboard";
        var empty = await client.GetFromJsonAsync<DashboardResponse>(url);
        var spool = await Spool();
        var job = await Start(spool);
        var live = await client.GetFromJsonAsync<DashboardResponse>(url);
        (await Finish(job, spool)).EnsureSuccessStatusCode();
        var source = (await client.GetFromJsonAsync<JobResponse>(job))!;
        var input = new CostInput("PLN", 2, 12, [new(60, 750, 75, "PLN", spool)], 0, null, 0,
            0, null, 0, 0, "Markup", 0, source.Id, true, source.Plan.PrinterId);
        foreach (var estimate in new[] { input, input with { Extras = 2 }, input with { WearRate = null } })
        {
            (await client.PostAsJsonAsync("/api/v1/cost-estimates", estimate)).EnsureSuccessStatusCode();
        }

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        db.CostSnapshots.Add(new CostSnapshot(Guid.NewGuid(), Guid.NewGuid(), DateTimeOffset.UtcNow.AddSeconds(5),
            input, CostCalculator.Calculate(input with { Extras = 999 })));
        await db.SaveChangesAsync();

        // Act
        var dashboard = (await client.GetFromJsonAsync<DashboardResponse>(url + "?period=all"))!;
        var eur = (await client.GetFromJsonAsync<DashboardResponse>(url + "?currency=EUR"))!;

        // Assert
        Assert.IsNull(empty!.Summary.Cost);
        Assert.HasCount(1, live!.Printing);
        Assert.IsEmpty(dashboard.Printing);
        Assert.AreEqual(1, dashboard.Catalog.ActiveProjects);
        Assert.AreEqual(40m, dashboard.Catalog.RemainingGrams);
        Assert.HasCount(1, dashboard.Catalog.Alerts);
        Assert.AreEqual(1, dashboard.Summary.Failed);
        Assert.AreEqual(60m, dashboard.Activity.Single().Grams);
        Assert.AreEqual(12L, dashboard.Summary.Minutes);
        Assert.AreEqual(8m, dashboard.Summary.Cost);
        Assert.IsNull(eur.Summary.Cost);
        Assert.AreEqual(1, eur.Summary.Unpriced);
        Assert.AreEqual(HttpStatusCode.BadRequest, (await client.GetAsync(url + "?period=bad")).StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, (await client.GetAsync(url + "?currency=bad")).StatusCode);
    }

    [TestMethod]
    public async Task InsufficientSecondSpoolLeavesBothBalancesAndJobUntouched()
    {
        // Arrange
        var ids = new[] { await Spool(), await Spool() }.Order().ToArray();
        var job = await Start(ids);
        var adjustment = new AdjustmentRequest(Guid.NewGuid(), -50, "Weighed", true);
        var url = $"/api/v1/filaments/{ids[1]}/movements";
        (await client.PostAsJsonAsync(url, adjustment)).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync(url, adjustment)).EnsureSuccessStatusCode();

        // Act
        var response = await Finish(job, ids);

        // Assert
        Assert.AreEqual(HttpStatusCode.Conflict, response.StatusCode);
        Assert.IsEmpty(await History(ids[0]));
        Assert.AreEqual(50m, (await History(ids[1])).Single().BalanceGrams);
        Assert.AreEqual("Printing", (await client.GetFromJsonAsync<JobResponse>(job))!.Status);
    }

    [TestMethod]
    public async Task PricingMatchesRecordedJobQuantities()
    {
        // Arrange
        var spool = await Spool();
        var path = await Start(spool);
        (await Finish(path, spool)).EnsureSuccessStatusCode();
        var job = (await client.GetFromJsonAsync<JobResponse>(path))!;
        var actual = new CostInput("PLN", 2, 12, [new(60, 750, 75, "PLN")], 0, null, 0,
            0, null, 0, 0, "Markup", 0, job.Id, true, job.Plan.PrinterId);
        var planned = actual with { Actual = false, Minutes = 20, Materials = [new(150, 750, 75, "PLN", spool)] };
        const string url = "/api/v1/cost-estimates/preview";

        // Act
        var missingLink = await client.PostAsJsonAsync(url, actual);
        var usage = await client.PostAsJsonAsync(url, actual with { Materials = [new(60, 750, 75, "PLN", spool)] });
        var estimate = await client.PostAsJsonAsync(url, planned);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, missingLink.StatusCode);
        Assert.AreEqual(6m, (await usage.Content.ReadFromJsonAsync<CostResult>())!.KnownCost);
        Assert.AreEqual(15m, (await estimate.Content.ReadFromJsonAsync<CostResult>())!.KnownCost);
        Assert.HasCount(1, await History(spool));
    }

    private async Task<Guid> Create(string path, object input)
    {
        var response = await client.PostAsJsonAsync("/api/v1/" + path, input);
        response.EnsureSuccessStatusCode();
        return Guid.Parse(response.Headers.Location!.ToString().Split('/').Last());
    }

    private Task<HttpResponseMessage> Finish(string job, params Guid[] ids) =>
        client.PostAsJsonAsync(job + "/finalize", new FinalizeRequest("Failed", 12,
            ids.Select(id => new UsageRequest(id, 60, 40, 15, 5)).ToArray(), null, true, true));

    private async Task<MovementResponse[]> History(Guid id) =>
        (await client.GetFromJsonAsync<MovementResponse[]>($"/api/v1/filaments/{id}/movements"))!;

    private Task<Guid> Spool() => Create("filaments",
        new CreateSpoolRequest(new SpoolMetadata("Maker", "PLA", "Mint"), 750, 100));

    private async Task<string> Start(params Guid[] ids)
    {
        var printer = await Create("printers", new CreatePrinterRequest("Desk", "Maker", "Test", new VolumeDto(10, 20, 30), 42.5m));
        var project = await Create("projects", new ProjectRequest("Clip", "ReadyToPrint", "MyDesign"));
        var job = await Create("jobs", new JobRequest(project, printer, 2, 20,
            ids.Select(id => new EstimateRequest(id, 150)).ToArray(), null));
        var path = "/api/v1/jobs/" + job;
        (await client.PostAsync(path + "/plan", null)).EnsureSuccessStatusCode();
        (await client.PostAsync(path + "/start", null)).EnsureSuccessStatusCode();
        return path;
    }
}
