using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Api.Contracts.Listings;
using PrintMindAI.Api.Contracts.Media;
using PrintMindAI.Api.Contracts.Projects;
using PrintMindAI.Domain.Media;
using PrintMindAI.Infrastructure.Persistence;
using SkiaSharp;
using Testcontainers.PostgreSql;

namespace PrintMindAI.IntegrationTests;

[TestClass]
[TestCategory("Docker")]
public sealed class MediaApiTests
{
    private const string Url = "/api/v1/images";
    private readonly string root = Directory.CreateTempSubdirectory("pm-media-").FullName;
    private readonly PostgreSqlContainer postgres = new PostgreSqlBuilder("postgres:18.7").Build();
    private HttpClient client = null!;
    private WebApplicationFactory<Program> factory = null!;

    [TestInitialize]
    public async Task Initialize()
    {
        await postgres.StartAsync();
        var connection = postgres.GetConnectionString();
        factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
            builder.UseSetting("ConnectionStrings:PrintMind", connection).UseSetting("Media:Root", root)
                .UseSetting("Media:MaxPixels", "10000").UseSetting("Media:MaxBytes", "4096"));
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        Assert.IsTrue(connection == db.Database.GetConnectionString(), "Unexpected test database.");
        await db.Database.MigrateAsync();
        client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-PrintMind", "media");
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
        Directory.Delete(root, true);
    }

    [TestMethod]
    public async Task ListingsPreserveSnapshotsAndRequireReview()
    {
        // Arrange
        const string endpoint = "/api/v1/listings";
        var created = await client.PostAsJsonAsync("/api/v1/projects", new ProjectRequest("Clip", "Idea", "MyDesign"));
        var project = Guid.Parse(created.Headers.Location!.ToString().Split('/').Last());
        (await Upload(Picture(SKEncodedImageFormat.Png), "clip.png", "image/png", project)).EnsureSuccessStatusCode();
        var photo = (await List()).Single();
        var request = new GenerateListingRequest(project, null, [photo.Id], "en", "", "", "", "", "", "");

        // Act
        var invalid = await client.PostAsJsonAsync(endpoint, request with { JobId = Guid.NewGuid() });
        var missing = await client.PostAsJsonAsync(endpoint, request with { PhotoIds = [Guid.NewGuid()] });
        var response = await client.PostAsJsonAsync(endpoint, request);
        response.EnsureSuccessStatusCode();
        var first = (await response.Content.ReadFromJsonAsync<ListingResponse>())!;
        var path = endpoint + "/" + first.DraftId;

        // Assert
        Assert.AreEqual(HttpStatusCode.NotFound, invalid.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.AreEqual("", first.Content.Printing);
        Assert.AreEqual("Clip", first.Content.Title);
        Assert.AreEqual(HttpStatusCode.Conflict,
            (await client.PostAsJsonAsync(path + "/Approve", new RevisionRequest(1))).StatusCode);

        // Act
        var edit = new UpdateListingRequest(1, first.Content with { Description = "Manual description" });
        (await client.PutAsJsonAsync(path, edit)).EnsureSuccessStatusCode();
        var stale = await client.PutAsJsonAsync(path, edit);
        (await client.PostAsJsonAsync(path + "/Review", new RevisionRequest(2))).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync(path + "/Approve", new RevisionRequest(3))).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync(path + "/regenerate", request with
        {
            ExpectedVersion = 4,
            Language = "pl",
            Materials = "PLA",
            Printing = "0.2 mm"
        })).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync(path + "/Restore", new RevisionRequest(5, 4))).EnsureSuccessStatusCode();
        var rows = (await client.GetFromJsonAsync<ListingResponse[]>(path))!;
        var current = (await client.GetFromJsonAsync<ListingResponse[]>(endpoint))!.Single();

        // Assert
        Assert.AreEqual(HttpStatusCode.Conflict, stale.StatusCode);
        Assert.AreEqual(6, rows.Length);
        Assert.AreEqual("Draft", current.Status);
        Assert.AreEqual("Manual description", current.Content.Description);
        Assert.AreEqual("PLA", rows[1].Content.Materials);
        StringAssert.StartsWith(rows[1].Content.Summary, "Model do druku");
        Assert.AreEqual("Approved", rows[2].Status);
        Assert.AreEqual("", rows[5].Content.Description);
    }

    [TestMethod]
    public async Task EditReviewProtectsOriginalAndGatesZipAndCover()
    {
        // Arrange
        var created = await client.PostAsJsonAsync("/api/v1/projects", new ProjectRequest("Clip", "Idea", "MyDesign"));
        var project = Guid.Parse(created.Headers.Location!.ToString().Split('/').Last());
        var bytes = Picture(SKEncodedImageFormat.Png);
        (await Upload(bytes, "plate.png", "image/png", project)).EnsureSuccessStatusCode();
        var photo = (await List()).Single();
        var path = Url + "/" + photo.Id;
        var recipe = new ImageEditRecipe(new(0, 0, 16, 16), 8, 8, 90, false, false, new(5, 0, 0, 0));
        var request = new EditRequest(recipe);
        (await client.PostAsJsonAsync(path + "/edits", request)).EnsureSuccessStatusCode();
        var edit = (await List()).Single().Versions.Single(v => v.Kind == "Edited");
        var export = new ExportRequest([new(photo.Id, edit.Id)], new("jpeg", 85, 4), true);
        var review = path + "/versions/" + edit.Id;
        var cover = path + "/cover?versionId=" + edit.Id;

        // Act
        var pending = await client.PostAsJsonAsync(Url + "/export", export);
        var blocked = await client.PostAsync(cover, null);
        (await client.PostAsync(review + "/approve", null)).EnsureSuccessStatusCode();
        (await client.PostAsync(cover, null)).EnsureSuccessStatusCode();
        var response = await client.PostAsJsonAsync(Url + "/export", export);
        response.EnsureSuccessStatusCode();
        using var archive = new ZipArchive(await response.Content.ReadAsStreamAsync());
        using var entry = await archive.Entries.Single().OpenAsync();
        using var picture = SKBitmap.Decode(entry);
        (await client.PostAsJsonAsync(path + "/edits", request)).EnsureSuccessStatusCode();
        var second = (await List()).Single().Versions.Single(v => v.Status == "Pending");
        (await client.PostAsync(path + "/versions/" + second.Id + "/reject", null)).EnsureSuccessStatusCode();

        // Assert
        Assert.AreEqual(HttpStatusCode.Conflict, pending.StatusCode);
        Assert.AreEqual(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.AreEqual(recipe, edit.Recipe);
        Assert.AreEqual(4, picture.Width);
        Assert.AreEqual(edit.Id, (await List()).Single().CoverVersionId);
        Assert.AreEqual(HttpStatusCode.Conflict, (await client.PostAsync(review + "/reject", null)).StatusCode);
        Assert.AreEqual(HttpStatusCode.Conflict, (await client.PostAsJsonAsync(Url + "/export",
            export with { Items = [new(photo.Id, second.Id)] })).StatusCode);
        CollectionAssert.AreEqual(bytes, await client.GetByteArrayAsync(Version(photo, "Original")));
    }

    [TestMethod]
    public async Task OriginalSurvivesCoverChangeTrashAndRestore()
    {
        // Arrange
        var created = await client.PostAsJsonAsync("/api/v1/projects", new ProjectRequest("Clip", "Idea", "MyDesign"));
        var project = Guid.Parse(created.Headers.Location!.ToString().Split('/').Last());
        var bytes = Picture(SKEncodedImageFormat.Png);
        (await Upload(bytes, "clip.png", "image/png", project)).EnsureSuccessStatusCode();
        (await Upload(Picture(SKEncodedImageFormat.Jpeg), "side.jpg", "image/jpeg", project)).EnsureSuccessStatusCode();
        var rows = await List();
        var first = rows.Single(r => r.IsCover);
        var second = rows.Single(r => !r.IsCover);
        var path = Url + "/" + second.Id;

        // Act
        (await client.PostAsync(path + "/cover", null)).EnsureSuccessStatusCode();
        var selected = (await List()).Single(r => r.IsCover);
        (await client.PostAsync(path + "/trash", null)).EnsureSuccessStatusCode();
        var fallback = (await List()).Single();
        (await client.PostAsync(path + "/restore", null)).EnsureSuccessStatusCode();
        var original = await client.GetByteArrayAsync(Version(first, "Original"));
        var preview = await client.GetByteArrayAsync(Version(second, "Thumbnail"));

        // Assert
        Assert.AreEqual("clip.png", first.Name);
        Assert.AreEqual(second.Id, selected.Id);
        Assert.IsTrue(fallback.IsCover);
        CollectionAssert.AreEqual(bytes, original);
        Assert.AreEqual(137, (int)preview[0]);
        Assert.HasCount(2, await List());
        Assert.IsTrue(Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories).Count() == 4);
    }

    [TestMethod]
    public async Task RejectsCorruptionMismatchesAndOversize()
    {
        // Arrange
        var data = Picture(SKEncodedImageFormat.Png);

        // Act
        var fake = await Upload(data, "x.jpg", "image/jpeg");
        var broken = await Upload(data[..^10], "x.png", "image/png");
        var large = await Upload(new byte[4097], "x.png", "image/png");
        var dimensions = await Upload(Picture(SKEncodedImageFormat.Png, 101), "x.png", "image/png");
        var unknown = await Upload(data, "x.png", "image/png", Guid.NewGuid());

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, fake.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, broken.StatusCode);
        Assert.AreEqual(HttpStatusCode.RequestEntityTooLarge, large.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, dimensions.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.IsEmpty(await List());
    }

    [TestMethod]
    public async Task WebpRequiresConfirmedPurgeAndOwnerAccess()
    {
        // Arrange
        (await Upload(Picture(SKEncodedImageFormat.Webp), "test.webp", "image/webp")).EnsureSuccessStatusCode();
        var image = (await List()).Single();
        var path = Url + "/" + image.Id;
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<PrintMindDbContext>();
        var foreign = new ImageAsset(Guid.NewGuid(), "other.png", null, null);
        db.ImageAssets.Add(foreign);
        await db.SaveChangesAsync();

        // Act
        var forbidden = await client.PostAsync(Url + "/" + foreign.Id + "/trash", null);
        var active = await client.DeleteAsync(path + "?confirmed=true");
        (await client.PostAsync(path + "/trash", null)).EnsureSuccessStatusCode();
        var unconfirmed = await client.DeleteAsync(path);
        var removed = await client.DeleteAsync(path + "?confirmed=true");

        // Assert
        Assert.AreEqual(HttpStatusCode.NotFound, forbidden.StatusCode);
        Assert.AreEqual(HttpStatusCode.Conflict, active.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, unconfirmed.StatusCode);
        Assert.AreEqual(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await client.GetAsync(Version(image, "Original"))).StatusCode);
        Assert.IsEmpty(Directory.GetFiles(root, "*", SearchOption.AllDirectories));
        Assert.IsEmpty(await List());
    }

    private async Task<ImageResponse[]> List() => (await client.GetFromJsonAsync<ImageResponse[]>(Url))!;

    private static byte[] Picture(SKEncodedImageFormat format, int size = 32)
    {
        using var bitmap = new SKBitmap(size, size);
        bitmap.Erase(SKColors.Teal);
        using var encoded = bitmap.Encode(format, 90);
        return encoded.ToArray();
    }

    private async Task<HttpResponseMessage> Upload(byte[] bytes, string name, string type, Guid? project = null)
    {
        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new(type);
        form.Add(file, "file", name);
        if (project.HasValue)
        {
            form.Add(new StringContent(project.ToString()!), "projectId");
        }

        return await client.PostAsync(Url, form);
    }

    private static string Version(ImageResponse row, string kind) =>
        $"{Url}/{row.Id}/versions/{row.Versions.Single(v => v.Kind == kind).Id}";
}
