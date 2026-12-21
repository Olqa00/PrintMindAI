using System.IO.Compression;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media.Queries.ExportImageVersions;

public sealed class ExportImageVersionsQueryHandler(
    ICurrentUser user,
    IImageRepository repository,
    IImageStorage storage,
    IImageEditor editor,
    ILogger<ExportImageVersionsQueryHandler> logger) : IQueryHandler<ExportImageVersionsQuery, ImageContent>
{
    public async Task<ImageContent> HandleAsync(ExportImageVersionsQuery query, CancellationToken token)
    {
        if (query.Items is not { Length: > 0 and <= 10 } || (!query.Zip && query.Items.Length != 1) ||
            query.Items.Any(item => item == null) || query.Items.Distinct().Count() != query.Items.Length)
        {
            throw new ArgumentException("Select one to ten unique edits.");
        }

        query.Options.Validate();
        var result = new MemoryStream();
        try
        {
            using var archive = query.Zip ? new ZipArchive(result, ZipArchiveMode.Create, true) : null;
            foreach (var item in query.Items)
            {
                var asset = await repository.GetAsync(user.UserId, item.Id, token);
                var version = asset.Versions.SingleOrDefault(v => v.Id == item.VersionId) ?? throw new KeyNotFoundException();
                if (asset.TrashedAtUtc.HasValue || version.Status != EditStatus.Approved)
                {
                    throw new InvalidOperationException("Only approved edits can be exported.");
                }

                await using var source = storage.Open(user.UserId, asset.Id, version.Id);
                var bytes = await editor.RenderAsync(source, null, query.Options, token);
                if (result.Length + bytes.Length > 256L * 1024 * 1024)
                {
                    throw new ArgumentException("Export too large.");
                }

                if (archive == null)
                {
                    await result.WriteAsync(bytes, token);
                }
                else
                {
                    var entry = archive.CreateEntry($"{version.Id:N}.{query.Options.Format}", CompressionLevel.NoCompression);
                    await using var output = await entry.OpenAsync(token);
                    await output.WriteAsync(bytes, token);
                }
            }
        }
        catch
        {
            await result.DisposeAsync();
            throw;
        }

        result.Position = 0;
        logger.LogInformation("Exported {Count} approved versions", query.Items.Length);
        return query.Zip ? new ImageContent(result, "application/zip", "PrintMind.zip") :
            new ImageContent(result, "image/" + query.Options.Format, "PrintMind." + query.Options.Format);
    }
}
