using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Filaments.Exceptions;

namespace PrintMindAI.Application.Filaments.Commands.ArchiveSpool;

public sealed class ArchiveSpoolCommandHandler(
    ICurrentUser user,
    IFilamentRepository repository,
    ILogger<ArchiveSpoolCommandHandler> logger) : ICommandHandler<ArchiveSpoolCommand, bool>
{
    public async Task<bool> HandleAsync(ArchiveSpoolCommand command, CancellationToken token)
    {
        var spool = await repository.FindAsync(user.UserId, command.Id, token);
        if (spool is null)
        {
            logger.LogWarning("Spool {SpoolId} was not found", command.Id);
            return false;
        }

        if (spool.ArchivedAtUtc.HasValue)
        {
            return true;
        }

        spool.Archive();
        try
        {
            await repository.SaveAsync(token);
        }
        catch (SpoolArchivedException)
        {
            // Another request already archived this spool.
            return true;
        }

        logger.LogInformation("Archived spool {SpoolId}", spool.Id);
        return true;
    }
}
