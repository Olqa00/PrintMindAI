using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Projects.Exceptions;

namespace PrintMindAI.Application.Projects.Commands.UpdateProject;

public sealed class UpdateProjectCommandHandler(
    ICurrentUser user,
    IProjectRepository repository,
    ILogger<UpdateProjectCommandHandler> logger) : ICommandHandler<UpdateProjectCommand, ProjectView?>
{
    public async Task<ProjectView?> HandleAsync(UpdateProjectCommand command, CancellationToken token)
    {
        var project = await repository.FindAsync(user.UserId, command.Id, token);
        if (project is null)
        {
            logger.LogWarning("Project {ProjectId} was not found", command.Id);
            return null;
        }

        if (project.ArchivedAtUtc.HasValue)
        {
            logger.LogWarning("Cannot edit archived project {ProjectId}", command.Id);
            throw new ProjectArchivedException();
        }

        project.Update(command.Details);
        await repository.SaveAsync(token);
        logger.LogInformation("Updated project {ProjectId}", project.Id);
        return ProjectView.From(project);
    }
}
