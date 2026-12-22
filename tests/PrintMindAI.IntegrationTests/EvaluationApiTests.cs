using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Application.Evaluations;
using PrintMindAI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace PrintMindAI.IntegrationTests;

[TestClass]
public sealed class EvaluationApiTests
{
    private const string Path = "/api/v1/evaluations";

    [TestMethod]
    public async Task ProductionHidesBothRoutes()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.UseEnvironment("Production"));
        using var client = factory.CreateClient();

        // Act
        using var get = await client.GetAsync(Path);
        using var post = await client.PostAsJsonAsync(Path, new { });

        // Assert
        Assert.AreEqual(HttpStatusCode.NotFound, get.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, post.StatusCode);
    }

    [TestMethod]
    [TestCategory("Docker")]
    public async Task ImportRejectsPrivateIncompleteAndDuplicateRuns()
    {
        // Arrange
        await using var postgres = new PostgreSqlBuilder("postgres:18.7").Build();
        await postgres.StartAsync();
        var connection = postgres.GetConnectionString();
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
            b.UseEnvironment("Development").UseSetting("ConnectionStrings:PrintMind", connection));
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        Assert.IsTrue(connection == db.Database.GetConnectionString());
        await db.Database.MigrateAsync();
        using var client = factory.CreateClient();
        var checks = EvaluationResult.Metrics.Select(m => new EvaluationCheck(m.Key, m.Value, false, 1, "Mismatch")).ToArray();
        var run = new EvaluationResult(Guid.NewGuid(), DateTime.UtcNow, EvaluationResult.CurrentSuite,
            "Synthetic", EvaluationResult.CurrentEngines, checks);
        await scope.ServiceProvider.GetRequiredService<IEvaluationHistory>()
            .AddAsync(Guid.NewGuid(), run with { Id = Guid.NewGuid() }, CancellationToken.None);

        async Task<HttpStatusCode> Post(EvaluationResult data)
        {
            using var content = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(Path, content);
            return response.StatusCode;
        }

        // Act
        var missing = await Post(run);
        client.DefaultRequestHeaders.Add("X-PrintMind", "evaluation");
        var local = await Post(run with { Dataset = "Private" });
        var partial = await Post(run with { Checks = [] });
        var accepted = await Post(run);
        var duplicate = await Post(run);
        var history = await client.GetFromJsonAsync<EvaluationResult[]>(Path);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, missing);
        Assert.AreEqual(HttpStatusCode.BadRequest, local);
        Assert.AreEqual(HttpStatusCode.BadRequest, partial);
        Assert.AreEqual(HttpStatusCode.NoContent, accepted);
        Assert.AreEqual(HttpStatusCode.Conflict, duplicate);
        Assert.AreEqual(run.Id, history!.Single().Id);
        Assert.IsFalse(history![0].Checks[0].Passed);
    }
}
