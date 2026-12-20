using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.TrashImage;

public sealed class TrashImageCommandHandler(
    ICurrentUser user,
    IImageRepository repository,
    ILogger<TrashImageCommandHandler> logger) : ICommandHandler<TrashImageCommand, bool>
{
    public async Task<bool> HandleAsync(TrashImageCommand command, CancellationToken token)
    {
        var asset = await repository.GetAsync(user.UserId, command.Id, token);
        asset.Trash();
        await repository.SaveAsync(asset, token);
        logger.LogInformation("TrashImage completed for {AssetId}", asset.Id);
        return true;
    }
}
