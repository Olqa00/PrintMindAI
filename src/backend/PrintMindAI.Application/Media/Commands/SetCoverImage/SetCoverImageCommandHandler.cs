using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.SetCoverImage;

public sealed class SetCoverImageCommandHandler(
    ICurrentUser user,
    IImageRepository repository,
    ILogger<SetCoverImageCommandHandler> logger) : ICommandHandler<SetCoverImageCommand, bool>
{
    public async Task<bool> HandleAsync(SetCoverImageCommand command, CancellationToken token)
    {
        var asset = await repository.GetAsync(user.UserId, command.Id, token);
        asset.SelectCover(command.VersionId);
        await repository.SaveAsync(asset, token);
        logger.LogInformation("SetCoverImage completed for {AssetId}", asset.Id);
        return true;
    }
}
