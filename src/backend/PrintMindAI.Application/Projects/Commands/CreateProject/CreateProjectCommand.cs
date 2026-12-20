using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Projects.Commands.CreateProject;

public sealed record CreateProjectCommand(ProjectDetails Details) : ICommand<ProjectView>;
