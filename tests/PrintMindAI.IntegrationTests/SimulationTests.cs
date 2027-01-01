using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Api.Contracts.AI;
using PrintMindAI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace PrintMindAI.IntegrationTests;

[TestClass]
public sealed class SimulationTests
{
    private const string Path = "/api/v1/ai/diagnostics";

    [TestMethod]
    public async Task DiagnosticInputRejectsExtraInstructions()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-PrintMind", "simulation");
        var request = new { Capability = "Listing", Scenario = "Success", Prompt = "Untrusted text" };

        // Act
        using var response = await client.PostAsJsonAsync(Path, request);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [TestMethod]
    [DataRow("Mode", "Live")]
    [DataRow("AllowExternalCalls", "true")]
    [DataRow("MonthlyBudgetUsd", "1")]
    public async Task UnsafeConfigurationFailsClosed(string key, string value)
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("AI:" + key, value));

        // Act
        var error = Assert.Throws<InvalidOperationException>(() => factory.CreateClient());

        // Assert
        StringAssert.Contains(error.Message, "zero budget");
    }

    [TestMethod]
    public async Task ProductionDoesNotExposeDiagnostics()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseEnvironment("Production"));
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync(Path);
        using var post = await client.PostAsJsonAsync(Path, new SimulationRequest("Listing", "Success"));

        // Assert
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, post.StatusCode);
    }

    [TestMethod]
    [TestCategory("Docker")]
    public async Task DevelopmentValidatesRequestsAndScopesHistory()
    {
        // Arrange
        await using var postgres = new PostgreSqlBuilder("postgres:18.7").Build();
        await postgres.StartAsync();
        var connection = postgres.GetConnectionString();
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseEnvironment("Development").UseSetting("ConnectionStrings:PrintMind", connection));
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        Assert.IsTrue(connection == db.Database.GetConnectionString());
        await db.Database.MigrateAsync();
        db.AiOperations.Add(new(Guid.NewGuid(), Guid.NewGuid(), "Listing", DateTime.UtcNow, 1, "Simulated", "Other"));
        await db.SaveChangesAsync();
        using var client = factory.CreateClient();

        // Act
        using var missing = await client.PostAsJsonAsync(Path, new SimulationRequest("Listing", "Success"));
        client.DefaultRequestHeaders.Add("X-PrintMind", "simulation");
        using var invalid = await client.PostAsJsonAsync(Path, new SimulationRequest("Listing", "99"));
        foreach (var capability in new[] { "Listing", "Diagnosis" })
        {
            foreach (var (scenario, status) in new[] { ("Success", "Succeeded"), ("InvalidJson", "InvalidResponse"),
                ("InvalidSchema", "InvalidResponse"), ("Refusal", "Refused"), ("Timeout", "TimedOut") })
            {
                using var response = await client.PostAsJsonAsync(Path, new SimulationRequest(capability, scenario));
                response.EnsureSuccessStatusCode();
                var row = await response.Content.ReadFromJsonAsync<OperationResponse>();
                Assert.AreEqual(status, row?.Status);
                Assert.AreEqual("Simulated", row?.Mode);
            }
        }

        var history = await client.GetFromJsonAsync<OperationResponse[]>(Path);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, missing.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.AreEqual(10, history?.Length);
        Assert.IsFalse(history!.Any(row => row.Status == "Other"));
        Assert.AreEqual(11, await db.AiOperations.CountAsync());
    }
}
