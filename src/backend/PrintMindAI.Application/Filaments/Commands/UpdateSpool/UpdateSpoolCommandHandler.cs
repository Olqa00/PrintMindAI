using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Filaments.Exceptions;

namespace PrintMindAI.Application.Filaments.Commands.UpdateSpool;

public sealed class UpdateSpoolCommandHandler(
    ICurrentUser user,
    IFilamentRepository repository,
    ILogger<UpdateSpoolCommandHandler> logger) : ICommandHandler<UpdateSpoolCommand, SpoolView?>
{
    public async Task<SpoolView?> HandleAsync(UpdateSpoolCommand command, CancellationToken token)
    {
        var spool = await repository.FindAsync(user.UserId, command.Id, token);
        if (spool is null)
        {
            logger.LogWarning("Spool {SpoolId} was not found", command.Id);
            return null;
        }

        if (spool.ArchivedAtUtc.HasValue)
        {
            logger.LogWarning("Cannot edit archived spool {SpoolId}", command.Id);
            throw new SpoolArchivedException();
        }

        spool.Update(command.Details);
        await repository.SaveAsync(token);
        logger.LogInformation("Updated spool {SpoolId}", spool.Id);
        return SpoolView.From(spool);
    }
}
