using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media.Commands.UploadImage;

public sealed class UploadImageCommandHandler(
    ICurrentUser user,
    IImageRepository repository,
    IImageStorage storage,
    IImageProcessor processor,
    ILogger<UploadImageCommandHandler> logger) : ICommandHandler<UploadImageCommand, Guid>
{
    public async Task<Guid> HandleAsync(UploadImageCommand command, CancellationToken token)
    {
        var asset = new ImageAsset(user.UserId, command.Name, command.ProjectId, command.JobId);
        await repository.CheckLinksAsync(user.UserId, command.ProjectId, command.JobId, token);
        var processed = await processor.DecodeAsync(command.Data, command.Name, command.MediaType, token);
        var original = new ImageVersion(Guid.NewGuid(), asset.Id, ImageVersionKind.Original,
            processed.MediaType, processed.Width, processed.Height, command.Data.Length, asset.CreatedAtUtc);
        var preview = new ImageVersion(Guid.NewGuid(), asset.Id, ImageVersionKind.Thumbnail,
            "image/png", processed.ThumbnailWidth, processed.ThumbnailHeight, processed.Thumbnail.Length, asset.CreatedAtUtc);
        asset.Versions.AddRange([original, preview]);
        try
        {
            await storage.WriteAsync(user.UserId, asset.Id, original.Id, command.Data, token);
            await storage.WriteAsync(user.UserId, asset.Id, preview.Id, processed.Thumbnail, token);
            await repository.AddAsync(asset, token);
        }
        catch
        {
            await storage.DeleteAsync(user.UserId, asset.Id);
            throw;
        }
        logger.LogInformation("UploadImage completed for {AssetId}", asset.Id);
        return asset.Id;
    }
}
