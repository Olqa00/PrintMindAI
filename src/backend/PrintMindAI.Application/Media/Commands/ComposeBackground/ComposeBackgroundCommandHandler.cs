using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media.Commands.ComposeBackground;

public sealed class ComposeBackgroundCommandHandler(ICurrentUser user, IImageRepository repository,
    IImageStorage storage, IBackgroundCompositor compositor, ILogger<ComposeBackgroundCommandHandler> logger)
    : ICommandHandler<ComposeBackgroundCommand, Guid>
{
    public async Task<Guid> HandleAsync(ComposeBackgroundCommand command, CancellationToken token)
    {
        if (!command.Approved || command.Id == command.SourceId || command.Mask is not { Length: > 0 and <= 524288 })
        {
            throw new ArgumentException("Approve a valid mask and choose a different background.");
        }

        var asset = await Active(command.Id, token);
        var settings = new BackgroundSettings(Guid.NewGuid(), command.Width, command.Height, command.Style,
            command.Variant, command.SourceId, DateTimeOffset.UtcNow);
        await using var custom = command.SourceId is Guid id ? OpenOriginal(await Active(id, token)) : null;
        await using var original = OpenOriginal(asset);
        var result = await compositor.ComposeAsync(original, custom, settings, command.Mask, token);
        var version = ImageVersion.Composed(asset.Id, settings, result.Width, result.Height, result.Png.Length);
        asset.AddEdit(version);
        try
        {
            await storage.WriteAsync(user.UserId, asset.Id, settings.MaskId, command.Mask, token);
            await storage.WriteAsync(user.UserId, asset.Id, version.Id, result.Png, token);
            await repository.SaveAsync(asset, token);
        }
        catch
        {
            storage.DeleteVersion(user.UserId, asset.Id, settings.MaskId);
            storage.DeleteVersion(user.UserId, asset.Id, version.Id);
            throw;
        }

        logger.LogInformation("Saved pending composition {VersionId}", version.Id);
        return version.Id;
    }

    private async Task<ImageAsset> Active(Guid id, CancellationToken token)
    {
        var asset = await repository.GetAsync(user.UserId, id, token);
        return asset.TrashedAtUtc.HasValue ? throw new InvalidOperationException("Restore first.") : asset;
    }

    private Stream OpenOriginal(ImageAsset asset) =>
        storage.Open(user.UserId, asset.Id, asset.Versions.Single(v => v.Kind == ImageVersionKind.Original).Id);
}
