using System.IO.Compression;
using System.Text;
using PrintMindAI.Application.Media;
using PrintMindAI.Application.Publications;
using PrintMindAI.Domain.Listings;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Infrastructure.Publications;

internal sealed class PublicationWriter(IImageStorage storage, IImageEditor editor) : IPublicationWriter
{
    private const long MaxBytes = 256L * 1024 * 1024;

    public async Task<ImageContent> BuildAsync(PublicationExport export, ListingRevision revision, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var settings = export.Settings;
        var prefix = $"{settings.Label}-{export.DraftId:N}-{export.Language}-v{export.Version}";
        var documents = PublicationDocuments.Create(export, revision);
        if (settings.Output != "zip")
        {
            var name = settings.Output switch
            {
                "json" => "manifest.json",
                "tags" => "tags.txt",
                "attribution" => "attribution.txt",
                _ => "listing." + settings.Output
            };
            var type = settings.Output switch
            {
                "json" => "application/json",
                "md" => "text/markdown",
                _ => "text/plain"
            };
            return new(new MemoryStream(Encoding.UTF8.GetBytes(documents[name])), type, prefix + "-" + name);
        }

        var stream = new MemoryStream();
        try
        {
            using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, true))
            {
                foreach (var (name, value) in documents)
                {
                    await using var text = await zip.CreateEntry(name).OpenAsync(token);
                    await text.WriteAsync(Encoding.UTF8.GetBytes(value), token);
                }

                for (var index = 0; index < settings.Photos.Length; index++)
                {
                    var photo = settings.Photos[index];
                    await using var source = storage.Open(export.OwnerId, photo.Id, photo.VersionId);
                    var bytes = await editor.RenderAsync(source, null, settings.Options, token);
                    if (stream.Length + bytes.Length > MaxBytes)
                    {
                        throw new ArgumentException("Archive exceeds the size limit.");
                    }

                    var path = PublicationDocuments.ImagePath(settings, index);
                    await using var entry = await zip.CreateEntry(path, CompressionLevel.NoCompression).OpenAsync(token);
                    await entry.WriteAsync(bytes, token);
                }
            }

            if (stream.Length > MaxBytes)
            {
                throw new ArgumentException("Archive exceeds the size limit.");
            }

            stream.Position = 0;
            return new(stream, "application/zip", prefix + ".zip");
        }
        catch
        {
            await stream.DisposeAsync();
            throw;
        }
    }
}
