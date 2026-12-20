using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.DeleteImage;

public sealed class DeleteImageCommandHandler(
    ICurrentUser user,
    IImageRepository repository,
    IImageStorage storage,
    ILogger<DeleteImageCommandHandler> logger) : ICommandHandler<DeleteImageCommand, bool>
{
    public async Task<bool> HandleAsync(DeleteImageCommand command, CancellationToken token)
    {
        var asset = await repository.GetAsync(user.UserId, command.Id, token);
        if (!command.Confirmed)
        {
            throw new ArgumentException("Permanent deletion requires confirmation.");
        }

        asset.BeginPurge();
        await repository.SaveAsync(asset, token);
        await storage.DeleteAsync(user.UserId, asset.Id);
        await repository.RemoveAsync(asset, token);
        logger.LogInformation("DeleteImage completed for {AssetId}", asset.Id);
        return true;
    }
}
