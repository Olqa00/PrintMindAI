using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Projects.Exceptions;

namespace PrintMindAI.Application.Projects.Commands.ArchiveProject;

public sealed class ArchiveProjectCommandHandler(
    ICurrentUser user,
    IProjectRepository repository,
    ILogger<ArchiveProjectCommandHandler> logger) : ICommandHandler<ArchiveProjectCommand, bool>
{
    public async Task<bool> HandleAsync(ArchiveProjectCommand command, CancellationToken token)
    {
        var project = await repository.FindAsync(user.UserId, command.Id, token);
        if (project is null)
        {
            logger.LogWarning("Project {ProjectId} was not found", command.Id);
            return false;
        }

        if (project.ArchivedAtUtc.HasValue)
        {
            return true;
        }

        project.Archive();
        try
        {
            await repository.SaveAsync(token);
        }
        catch (ProjectArchivedException)
        {
            // Another request already archived this project.
            return true;
        }

        logger.LogInformation("Archived project {ProjectId}", project.Id);
        return true;
    }
}
