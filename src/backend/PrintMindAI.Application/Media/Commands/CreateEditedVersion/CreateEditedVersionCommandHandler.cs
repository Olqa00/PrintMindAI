using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media.Commands.CreateEditedVersion;

public sealed class CreateEditedVersionCommandHandler(
    ICurrentUser user,
    IImageRepository repository,
    IImageStorage storage,
    IImageEditor editor,
    ILogger<CreateEditedVersionCommandHandler> logger) : ICommandHandler<CreateEditedVersionCommand, Guid>
{
    public async Task<Guid> HandleAsync(CreateEditedVersionCommand command, CancellationToken token)
    {
        var asset = await repository.GetAsync(user.UserId, command.Id, token);
        if (asset.TrashedAtUtc.HasValue)
        {
            throw new InvalidOperationException();
        }

        ArgumentNullException.ThrowIfNull(command.Recipe);
        var original = asset.Versions.Single(v => v.Kind == ImageVersionKind.Original);
        await using var stream = storage.Open(user.UserId, asset.Id, original.Id);
        var png = await editor.RenderAsync(stream, command.Recipe, new ImageExportOptions("png", 100, null), token);
        var version = ImageVersion.Edited(asset.Id, command.Recipe, png.Length);
        asset.AddEdit(version);
        try
        {
            await storage.WriteAsync(user.UserId, asset.Id, version.Id, png, token);
            await repository.SaveAsync(asset, token);
        }
        catch
        {
            storage.DeleteVersion(user.UserId, asset.Id, version.Id);
            throw;
        }

        logger.LogInformation("Saved pending edit {VersionId}", version.Id);
        return version.Id;
    }
}
