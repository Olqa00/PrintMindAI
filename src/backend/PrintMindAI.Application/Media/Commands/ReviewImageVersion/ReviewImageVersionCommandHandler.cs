using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media.Commands.ReviewImageVersion;

public sealed class ReviewImageVersionCommandHandler(
    ICurrentUser user,
    IImageRepository repository,
    ILogger<ReviewImageVersionCommandHandler> logger) : ICommandHandler<ReviewImageVersionCommand, bool>
{
    public async Task<bool> HandleAsync(ReviewImageVersionCommand command, CancellationToken token)
    {
        var asset = await repository.GetAsync(user.UserId, command.Id, token);
        if (asset.TrashedAtUtc.HasValue)
        {
            throw new InvalidOperationException();
        }

        var version = asset.Versions.SingleOrDefault(v => v.Id == command.VersionId) ?? throw new KeyNotFoundException();
        version.Review(command.Approve);
        await repository.SaveAsync(asset, token);
        logger.LogInformation("Reviewed edit {VersionId} with status {Status}", version.Id, version.Status);
        return true;
    }
}
