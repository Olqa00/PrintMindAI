using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.RestoreImage;

public sealed class RestoreImageCommandHandler(
    ICurrentUser user,
    IImageRepository repository,
    ILogger<RestoreImageCommandHandler> logger) : ICommandHandler<RestoreImageCommand, bool>
{
    public async Task<bool> HandleAsync(RestoreImageCommand command, CancellationToken token)
    {
        var asset = await repository.GetAsync(user.UserId, command.Id, token);
        asset.Restore();
        await repository.SaveAsync(asset, token);
        logger.LogInformation("RestoreImage completed for {AssetId}", asset.Id);
        return true;
    }
}
