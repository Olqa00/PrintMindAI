using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Projects.Commands.CreateProject;

public sealed class CreateProjectCommandHandler(
    ICurrentUser user,
    IProjectRepository repository,
    ILogger<CreateProjectCommandHandler> logger) : ICommandHandler<CreateProjectCommand, ProjectView>
{
    public async Task<ProjectView> HandleAsync(CreateProjectCommand command, CancellationToken token)
    {
        var project = new Project(user.UserId, command.Details);
        repository.Add(project);
        await repository.SaveAsync(token);
        logger.LogInformation("Created project {ProjectId}", project.Id);
        return ProjectView.From(project);
    }
}
