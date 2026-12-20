using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.AssignImage;

public sealed class AssignImageCommandHandler(
    ICurrentUser user,
    IImageRepository repository,
    ILogger<AssignImageCommandHandler> logger) : ICommandHandler<AssignImageCommand, bool>
{
    public async Task<bool> HandleAsync(AssignImageCommand command, CancellationToken token)
    {
        var asset = await repository.GetAsync(user.UserId, command.Id, token);
        asset.Assign(command.ProjectId, command.JobId);
        await repository.CheckLinksAsync(user.UserId, command.ProjectId, command.JobId, token);
        await repository.SaveAsync(asset, token);
        logger.LogInformation("AssignImage completed for {AssetId}", asset.Id);
        return true;
    }
}
