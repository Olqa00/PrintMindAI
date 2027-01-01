using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Projects;
using PrintMindAI.Application.Projects.Queries.GetProjects;

namespace PrintMindAI.IntegrationTests;

[TestClass]
public sealed class ApiTests
{
    [TestMethod]
    [DataRow("localhost", "https://example.invalid", 403)]
    [DataRow("example.invalid", null, 403)]
    [DataRow("127.0.0.1:5173", "http://127.0.0.1:5173", 200)]
    public async Task BrowserRequestsRequireLocalHostAndMatchingOrigin(string host, string? origin, int expected)
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Host = host;
        if (origin != null)
        {
            client.DefaultRequestHeaders.Add("Origin", origin);
        }

        // Act
        using var response = await client.GetAsync("/health");

        // Assert
        Assert.AreEqual(expected, (int)response.StatusCode);
    }

    [TestMethod]
    public async Task LargeJsonIsRejectedBeforeDispatch()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("Resources:MaxJsonBytes", "65536"));
        using var client = factory.CreateClient();
        using var content = new StringContent(new string(' ', 65537), System.Text.Encoding.UTF8, "application/json");

        // Act
        using var response = await client.PostAsync("/api/v1/projects", content);

        // Assert
        Assert.AreEqual(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        Assert.IsTrue(response.Headers.CacheControl?.NoStore == true);
    }

    [TestMethod]
    [DataRow("MaxConcurrentWrites", "0")]
    [DataRow("MaxJsonBytes", "4194305")]
    public void InvalidLimitsPreventStartup(string key, string value)
    {
        // Arrange
        using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("Resources:" + key, value));

        // Act
        var error = Assert.Throws<Microsoft.Extensions.Options.OptionsValidationException>(() => factory.CreateClient());

        // Assert
        StringAssert.Contains(error.Message, "Invalid resource limits");
    }

    [TestMethod]
    public async Task HealthReportsSuccessfulStartup()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/health");

        // Assert
        Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
        Assert.AreEqual("Healthy", await response.Content.ReadAsStringAsync());
    }

    [TestMethod]
    public async Task UnhandledFailureProducesOneSanitizedErrorWithMatchingTrace()
    {
        // Arrange
        const string marker = "private-test-value";
        var logs = new RecordingLoggerProvider();
        await using var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.ConfigureLogging(logging => logging.AddProvider(logs));
            builder.ConfigureServices(services =>
                services.AddScoped<IQueryHandler<GetProjectsQuery, IReadOnlyList<ProjectView>>>(
                    _ => throw new InvalidOperationException(marker)));
        });
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/api/v1/projects?query=" + marker);
        var body = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.AreEqual(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.AreEqual("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.IsFalse(body.Contains(marker, StringComparison.Ordinal));
        Assert.IsFalse(logs.Entries.Any(e => e.Message.Contains(marker, StringComparison.Ordinal)));
        var error = logs.Entries.Single(e => e.Level == LogLevel.Error);
        var traceId = response.Headers.GetValues("X-Trace-Id").Single();
        using var problem = JsonDocument.Parse(body);
        Assert.AreEqual(traceId, error.TraceId);
        Assert.AreEqual(traceId, problem.RootElement.GetProperty("traceId").GetString());
    }

    [TestMethod]
    public async Task UnknownRouteReturnsProblemDetails()
    {
        // Arrange
        await using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/missing");

        // Assert
        Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        Assert.AreEqual("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
