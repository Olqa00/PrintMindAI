using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Projects.Commands.UpdateProject;

public sealed record UpdateProjectCommand(Guid Id, ProjectDetails Details) : ICommand<ProjectView?>;
