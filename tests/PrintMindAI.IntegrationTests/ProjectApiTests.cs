using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Api.Contracts.Projects;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Projects;
using PrintMindAI.Application.Projects.Queries.GetProjectById;
using PrintMindAI.Application.Projects.Queries.GetProjects;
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
    public async Task ForeignProjectsAndAttachmentNamesArePrivate()
    {
        // Arrange
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        var other = new Project(Guid.NewGuid(), Input.ToDomain());
        db.Projects.Add(other);
        await db.SaveChangesAsync();
        client.DefaultRequestHeaders.Add("X-Owner-Id", other.OwnerId.ToString());
        var uri = $"{Url}/{other.Id}";

        // Act
        var list = await client.GetFromJsonAsync<ProjectResponse[]>(Url);

        // Assert
        Assert.IsEmpty(list!);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.GetAsync(uri)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.PutAsJsonAsync(uri, Input)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.PostAsync(uri + "/archive", null)).StatusCode);
    }

    [TestMethod]
    public async Task InvalidRequestsDoNotPersist()
    {
        // Arrange
        var requests = new object[]
        {
            Input with { Status = "0" }, Input with { OriginalUrl = "file:///x" },
            Input with { Title = " " },
            new { Input.Title, Input.Design, Input.Status, OwnerId = Guid.NewGuid() }
        };
        foreach (var request in requests)
        {
            // Act
            using var response = await client.PostAsJsonAsync(Url, request);

            // Assert
            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }
        Assert.IsEmpty((await client.GetFromJsonAsync<ProjectResponse[]>(Url))!);
    }

    [TestMethod]
    public async Task QueriesReturnUntrackedViewsAndArchiveRetryPreservesTimestamp()
    {
        // Arrange
        using var created = await client.PostAsJsonAsync(Url, Input);
        created.EnsureSuccessStatusCode();
        var uri = created.Headers.Location!;
        var item = await created.Content.ReadFromJsonAsync<ProjectResponse>();
        await using var scope = factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<PrintMindDbContext>();
        var get = services.GetRequiredService<IQueryHandler<GetProjectByIdQuery, ProjectView?>>();
        var list = services.GetRequiredService<IQueryHandler<GetProjectsQuery, IReadOnlyList<ProjectView>>>();

        // Act
        var detail = await get.HandleAsync(new GetProjectByIdQuery(item!.Id), CancellationToken.None);
        var items = await list.HandleAsync(new GetProjectsQuery(false), CancellationToken.None);

        // Assert
        Assert.AreEqual(item.Id, detail!.Id);
        Assert.AreEqual(item.Id, items.Single().Id);
        CollectionAssert.AreEqual(Input.AttachmentNames, items.Single().AttachmentNames.ToArray());
        Assert.AreEqual(Input.OriginalUrl, detail.OriginalUrl);
        Assert.IsEmpty(db.ChangeTracker.Entries().ToArray());

        // Act
        using var first = await client.PostAsync(uri + "/archive", null);
        var archived = await client.GetFromJsonAsync<ProjectResponse>(uri);
        using var retry = await client.PostAsync(uri + "/archive", null);
        var current = await client.GetFromJsonAsync<ProjectResponse>(uri);

        // Assert
        Assert.AreEqual(HttpStatusCode.NoContent, first.StatusCode);
        Assert.AreEqual(HttpStatusCode.NoContent, retry.StatusCode);
        Assert.IsNotNull(archived!.ArchivedAtUtc);
        Assert.AreEqual(archived.ArchivedAtUtc, current!.ArchivedAtUtc);
    }

    [TestMethod]
    public async Task RemixRoundTripAndArchive()
    {
        // Arrange
        var input = Input;

        // Act
        using var created = await client.PostAsJsonAsync(Url, input);

        // Assert
        Assert.AreEqual(HttpStatusCode.Created, created.StatusCode);
        var uri = created.Headers.Location!;
        var result = await client.GetFromJsonAsync<ProjectResponse>(uri);
        Assert.AreEqual("MakerWorld", result!.Details.Source);
        Assert.AreEqual(Input.OriginalUrl, result.Details.OriginalUrl);
        CollectionAssert.AreEqual(Input.AttachmentNames, result.Details.AttachmentNames);

        // Act
        using var edit = await client.PutAsJsonAsync(uri, Input with { Title = "Clip II", Status = "Completed" });

        // Assert
        edit.EnsureSuccessStatusCode();
        Assert.AreEqual("Clip II", (await client.GetFromJsonAsync<ProjectResponse[]>(Url))!.Single().Details.Title);

        // Act
        using var archive = await client.PostAsync(uri + "/archive", null);

        // Assert
        Assert.AreEqual(HttpStatusCode.NoContent, archive.StatusCode);
        Assert.IsEmpty((await client.GetFromJsonAsync<ProjectResponse[]>(Url))!);
        var archived = (await client.GetFromJsonAsync<ProjectResponse[]>(Url + "?archived=true"))!.Single();
        Assert.AreEqual("Archived", archived.Details.Status);
        Assert.IsNotNull(archived.ArchivedAtUtc);
        Assert.AreEqual(HttpStatusCode.Conflict, (await client.PutAsJsonAsync(uri, Input)).StatusCode);
    }
}
