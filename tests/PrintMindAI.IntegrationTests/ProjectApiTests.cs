using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrintMindAI.Api.Contracts.Projects;
using PrintMindAI.Domain.Projects;
using PrintMindAI.Infrastructure.Persistence;
using Testcontainers.PostgreSql;

namespace PrintMindAI.IntegrationTests;

[TestClass]
[TestCategory("Docker")]
public sealed class ProjectApiTests
{
    private const string Url = "/api/v1/projects";
    private static readonly ProjectRequest Input = new("Clip", "ReadyToPrint", "Remix",
        ModelUrl: "https://makerworld.com/en/models/1", OriginalUrl: "https://example.org/original",
        AttachmentNames: ["clip.3mf"]);
    private readonly PostgreSqlContainer postgres = new PostgreSqlBuilder("postgres:18.7").Build();
    private WebApplicationFactory<Program> factory = null!;
    private HttpClient client = null!;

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
        if (factory is not null) await factory.DisposeAsync();
        await postgres.DisposeAsync();
    }

    [TestMethod]
    public async Task RemixRoundTripAndArchive()
    {
        using var created = await client.PostAsJsonAsync(Url, Input);
        Assert.AreEqual(HttpStatusCode.Created, created.StatusCode);
        var uri = created.Headers.Location!;
        var result = await client.GetFromJsonAsync<ProjectResponse>(uri);
        Assert.AreEqual("MakerWorld", result!.Details.Source);
        Assert.AreEqual(Input.OriginalUrl, result.Details.OriginalUrl);
        CollectionAssert.AreEqual(Input.AttachmentNames, result.Details.AttachmentNames);
        using var edit = await client.PutAsJsonAsync(uri, Input with { Title = "Clip II", Status = "Completed" });
        edit.EnsureSuccessStatusCode();
        Assert.AreEqual("Clip II", (await client.GetFromJsonAsync<ProjectResponse[]>(Url))!.Single().Details.Title);
        Assert.AreEqual(HttpStatusCode.NoContent, (await client.PostAsync(uri + "/archive", null)).StatusCode);
        Assert.IsEmpty((await client.GetFromJsonAsync<ProjectResponse[]>(Url))!);
        var archived = (await client.GetFromJsonAsync<ProjectResponse[]>(Url + "?archived=true"))!.Single();
        Assert.AreEqual("Archived", archived.Details.Status);
        Assert.IsNotNull(archived.ArchivedAtUtc);
        Assert.AreEqual(HttpStatusCode.Conflict, (await client.PutAsJsonAsync(uri, Input)).StatusCode);
    }

    [TestMethod]
    public async Task InvalidRequestsDoNotPersist()
    {
        foreach (var request in new object[] { Input with { Status = "0" }, Input with { OriginalUrl = "file:///x" },
            Input with { Title = " " }, new { Input.Title, Input.Design, Input.Status, OwnerId = Guid.NewGuid() } })
            Assert.AreEqual(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(Url, request)).StatusCode);
        Assert.IsEmpty((await client.GetFromJsonAsync<ProjectResponse[]>(Url))!);
    }

    [TestMethod]
    public async Task ForeignProjectsAndAttachmentNamesArePrivate()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        var other = new Project(Guid.NewGuid(), Input.ToDomain());
        db.Projects.Add(other);
        await db.SaveChangesAsync();
        client.DefaultRequestHeaders.Add("X-Owner-Id", other.OwnerId.ToString());
        var uri = $"{Url}/{other.Id}";
        Assert.IsEmpty((await client.GetFromJsonAsync<ProjectResponse[]>(Url))!);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.GetAsync(uri)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.PutAsJsonAsync(uri, Input)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.PostAsync(uri + "/archive", null)).StatusCode);
    }
}
