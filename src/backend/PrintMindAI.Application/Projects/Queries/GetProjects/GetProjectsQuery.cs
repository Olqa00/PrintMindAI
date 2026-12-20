using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Projects.Queries.GetProjects;

public sealed record GetProjectsQuery(bool Archived) : IQuery<IReadOnlyList<ProjectView>>;
