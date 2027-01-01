using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Queries.GetImageVersion;

public sealed class GetImageVersionQueryHandler(
    ICurrentUser user,
    IImageRepository repository,
    IImageStorage storage,
    ILogger<GetImageVersionQueryHandler> logger) : IQueryHandler<GetImageVersionQuery, ImageContent>
{
    public async Task<ImageContent> HandleAsync(GetImageVersionQuery query, CancellationToken token)
    {
        var asset = await repository.GetAsync(user.UserId, query.Id, token);
        if (asset.Purging)
        {
            throw new KeyNotFoundException();
        }

        var version = asset.Versions.SingleOrDefault(v => v.Id == query.VersionId) ?? throw new KeyNotFoundException();
        if (version.Status.HasValue && query.Download)
        {
            throw new InvalidOperationException("Use approved export.");
        }

        if (query.Mask)
        {
            var settings = version.Background ?? throw new KeyNotFoundException();
            return new ImageContent(storage.Open(user.UserId, asset.Id, settings.MaskId),
                "application/octet-stream", "selection.bin");
        }

        logger.LogDebug("Opening image version {VersionId}", version.Id);
        return new ImageContent(storage.Open(user.UserId, asset.Id, version.Id), version.MediaType, asset.Name);
    }
}
