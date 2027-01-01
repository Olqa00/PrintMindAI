using System.IO.Compression;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PrintMindAI.Api.Contracts.Doctor;
using PrintMindAI.Api.Contracts.Listings;
using PrintMindAI.Api.Contracts.Media;
using PrintMindAI.Api.Contracts.Projects;
using PrintMindAI.Api.Contracts.Publications;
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
    public async Task BackgroundCompositionsPreserveSelectedPixelsAndRequireReview()
    {
        // Arrange
        var bytes = Picture(SKEncodedImageFormat.Png);
        (await Upload(bytes, "print.png", "image/png")).EnsureSuccessStatusCode();
        var photo = (await List()).Single();
        var path = Url + "/" + photo.Id;
        var endpoint = path + "/backgrounds";
        var mask = Enumerable.Repeat((byte)85, 128).ToArray();
        var request = new CompositionRequest(mask, 32, 32, "Studio", 1, null, true);

        // Act
        using var unapproved = await client.PostAsJsonAsync(endpoint, request with { Approved = false });
        using var empty = await client.PostAsJsonAsync(endpoint, request with { Mask = new byte[128] });
        using var missing = await client.PostAsJsonAsync(endpoint, request with { Style = "Custom", SourceId = Guid.NewGuid() });
        (await client.PostAsJsonAsync(endpoint, request)).EnsureSuccessStatusCode();
        var version = (await List()).Single().Versions.Single(v => v.Background != null);
        var review = path + "/versions/" + version.Id;
        var export = new ExportRequest([new(photo.Id, version.Id)], new("png", 100, null), false);
        using var blocked = await client.PostAsJsonAsync(Url + "/export", export);
        (await client.PostAsync(review + "/approve", null)).EnsureSuccessStatusCode();
        using var approved = await client.PostAsJsonAsync(Url + "/export", export);
        approved.EnsureSuccessStatusCode();
        using var png = SKBitmap.Decode(await approved.Content.ReadAsByteArrayAsync());
        var savedMask = await client.GetByteArrayAsync(review + "/mask");
        var original = await client.GetByteArrayAsync(path + "/versions/" + photo.Versions.Single(v => v.Kind == "Original").Id);

        // Assert
        Assert.AreEqual(HttpStatusCode.BadRequest, unapproved.StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, empty.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.AreEqual(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.AreEqual("Studio", version.Background!.Style);
        CollectionAssert.AreEqual(bytes, original);
        CollectionAssert.AreEqual(mask, savedMask);
        Assert.AreEqual(32, png.Width);
        Assert.AreEqual(32, png.Height);
        for (var y = 0; y < 32; y++)
        {
            for (var x = 0; x < 32; x++)
            {
                Assert.AreEqual(x % 2 == 0, png.GetPixel(x, y) == SKColors.Teal);
            }
        }
    }

    [TestMethod]
    public async Task DoctorChecksEvidenceAndPreservesRetests()
    {
        // Arrange
        const string endpoint = "/api/v1/diagnoses";
        (await Upload(Picture(SKEncodedImageFormat.Png), "test.png", "image/png")).EnsureSuccessStatusCode();
        var photo = (await List()).Single();
        client.DefaultRequestHeaders.Remove("X-PrintMind");
        client.DefaultRequestHeaders.Add("X-PrintMind", "doctor");
        var settings = new SettingsRequest("Fixture", "PLA", null, null, null, null, null, 0,
            null, null, null, null, null, null, null);
        var input = new AnalysisRequest(0, null, [photo.Id], "pl", "Rules", "Stringing", "Relevant",
            "Thin threads", settings);

        // Act
        var unavailable = await client.PostAsJsonAsync(endpoint, input with { PhotoIds = [Guid.NewGuid()] });
        var missingJob = await client.PostAsJsonAsync(endpoint, input with { JobId = Guid.NewGuid() });
        var created = await client.PostAsJsonAsync(endpoint, input);
        created.EnsureSuccessStatusCode();
        var row = (await created.Content.ReadFromJsonAsync<DiagnosisResponse>())!;
        var path = endpoint + "/" + row.CaseId;
        var trial = new AttemptRequest(1, "Retesting", "Compared profiles", null, null);
        (await client.PostAsJsonAsync(path + "/attempts", trial)).EnsureSuccessStatusCode();
        var stale = await client.PostAsJsonAsync(path + "/attempts", trial);
        (await client.PostAsJsonAsync(path + "/analyze", input with { ExpectedVersion = 2, Mode = "Simulation" }))
            .EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync(path + "/attempts",
            new AttemptRequest(3, "Resolved", null, "No threads", "Useful"))).EnsureSuccessStatusCode();
        var rows = (await client.GetFromJsonAsync<DiagnosisResponse[]>(path))!;
        var latest = (await client.GetFromJsonAsync<DiagnosisResponse[]>(endpoint))!.Single();

        // Assert
        Assert.AreEqual(HttpStatusCode.NotFound, unavailable.StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, missingJob.StatusCode);
        Assert.AreEqual(HttpStatusCode.Conflict, stale.StatusCode);
        Assert.AreEqual(4, rows.Length);
        Assert.AreEqual("Resolved", latest.Status);
        Assert.AreEqual("Useful", latest.Feedback);
        Assert.AreEqual("Simulated v1", rows[1].Report.Method);
        Assert.IsEmpty(rows[1].Report.Hypotheses);
        Assert.AreEqual("Compared profiles", rows[2].Changes);
        StringAssert.Contains(rows[3].Report.Source!, "stringing-or-oozing");
        StringAssert.Contains(rows[3].Report.Checks.Last(), "retrakcję");
    }

    [TestMethod]
    public async Task DraftDocumentsAndImagesUseRequestedFormats()
    {
        // Arrange
        var created = await client.PostAsJsonAsync("/api/v1/projects", new ProjectRequest("Cup", "Idea", "MyDesign"));
        var project = Guid.Parse(created.Headers.Location!.ToString().Split('/').Last());
        (await Upload(Picture(SKEncodedImageFormat.Png), "cup.png", "image/png", project)).EnsureSuccessStatusCode();
        var photo = (await List()).Single();
        var version = photo.Versions.Single(v => v.Kind == "Original");
        var generated = await client.PostAsJsonAsync("/api/v1/listings",
            new GenerateListingRequest(project, null, [photo.Id], "en", "", "", "", "", "", "cup"));
        var draft = (await generated.Content.ReadFromJsonAsync<ListingResponse>())!;
        var path = "/api/v1/listings/" + draft.DraftId + "/exports";
        client.DefaultRequestHeaders.Remove("X-PrintMind");
        client.DefaultRequestHeaders.Add("X-PrintMind", "publication");
        var request = new PublicationRequest(1, true, [new(photo.Id, version.Id)], "jpeg", 85, 12, "zip");

        // Act
        foreach (var output in new[] { "txt", "json", "tags", "attribution", "md" })
        {
            using var document = await client.PostAsJsonAsync(path, request with { Output = output });

            // Assert
            document.EnsureSuccessStatusCode();
            StringAssert.Contains(await document.Content.ReadAsStringAsync(), "DRAFT");
            StringAssert.Contains(document.Content.Headers.ContentDisposition!.FileName!, "DRAFT");
        }

        foreach (var (format, extension) in new[] { ("jpeg", "jpg"), ("webp", "webp") })
        {
            // Act
            using var package = await client.PostAsJsonAsync(path, request with { Format = format });
            package.EnsureSuccessStatusCode();
            using var archive = new ZipArchive(await package.Content.ReadAsStreamAsync());
            using var image = SKBitmap.Decode(archive.GetEntry("images/01-cover." + extension)!.Open());

            // Assert
            Assert.AreEqual(12, image.Height);
            StringAssert.Contains(package.Content.Headers.ContentDisposition!.FileName!, "DRAFT");
        }
    }

    [TestMethod]
    public async Task PublicationPackagesRespectApprovalOrderAndHistory()
    {
        // Arrange
        var created = await client.PostAsJsonAsync("/api/v1/projects",
            new ProjectRequest("../Clip", "Idea", "MyDesign", Description: "Model", Author: "Creator", License: "Example"));
        var project = Guid.Parse(created.Headers.Location!.ToString().Split('/').Last());
        (await Upload(Picture(SKEncodedImageFormat.Png, 32), "a.png", "image/png", project)).EnsureSuccessStatusCode();
        (await Upload(Picture(SKEncodedImageFormat.Png, 16), "b.png", "image/png", project)).EnsureSuccessStatusCode();
        var photos = await List();
        var selection = photos.OrderBy(p => p.Name).Select(p => new PublicationPhotoRequest(p.Id,
            p.Versions.Single(v => v.Kind == "Original").Id)).ToArray();
        var generated = await client.PostAsJsonAsync("/api/v1/listings",
            new GenerateListingRequest(project, null, selection.Select(p => p.Id).ToArray(),
                "pl", "PLA", "", "", "", "Notes", "clip"));
        var draft = (await generated.Content.ReadFromJsonAsync<ListingResponse>())!;
        var listing = "/api/v1/listings/" + draft.DraftId;
        var path = listing + "/exports";
        var request = new PublicationRequest(1, false, selection, "png", 90, 24, "zip");

        // Act
        client.DefaultRequestHeaders.Remove("X-PrintMind");
        client.DefaultRequestHeaders.Add("X-PrintMind", "publication");
        var denied = await client.PostAsJsonAsync(path, request);
        var working = await client.PostAsJsonAsync(path, request with { Draft = true, Photos = [], Output = "md" });
        (await client.PostAsJsonAsync(listing + "/Review", new RevisionRequest(1))).EnsureSuccessStatusCode();
        (await client.PostAsJsonAsync(listing + "/Approve", new RevisionRequest(2))).EnsureSuccessStatusCode();
        var stale = await client.PostAsJsonAsync(path, request);
        var result = await client.PostAsJsonAsync(path, request with { Version = 3 });
        result.EnsureSuccessStatusCode();
        using var zip = new ZipArchive(await result.Content.ReadAsStreamAsync());
        var history = (await client.GetFromJsonAsync<PublicationResponse[]>(path))!;

        // Assert
        Assert.AreEqual(HttpStatusCode.Conflict, denied.StatusCode);
        Assert.AreEqual(HttpStatusCode.Conflict, stale.StatusCode);
        StringAssert.Contains(await working.Content.ReadAsStringAsync(), "[DRAFT]");
        Assert.AreEqual(7, zip.Entries.Count);
        Assert.IsFalse(zip.Entries.Any(e => e.FullName.Contains("..") || e.FullName.StartsWith('/')));
        using var cover = SKBitmap.Decode(zip.GetEntry("images/01-cover.png")!.Open());
        using var second = SKBitmap.Decode(zip.GetEntry("images/02-photo.png")!.Open());
        Assert.AreEqual(24, cover.Width);
        Assert.AreEqual(16, second.Width);
        using var reader = new StreamReader(zip.GetEntry("manifest.json")!.Open());
        var json = await reader.ReadToEndAsync();
        StringAssert.Contains(json, "APPROVED");
        StringAssert.Contains(json, selection[0].VersionId.ToString());
        Assert.IsFalse(json.Contains("ownerId"));
        using var text = new StreamReader(zip.GetEntry("attribution.txt")!.Open());
        StringAssert.Contains(await text.ReadToEndAsync(), "Autor: Creator");
        Assert.AreEqual(2, history.Length);
        Assert.AreEqual(3, history[0].Selection.Version);
        Assert.IsTrue(history[1].Selection.Draft);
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
