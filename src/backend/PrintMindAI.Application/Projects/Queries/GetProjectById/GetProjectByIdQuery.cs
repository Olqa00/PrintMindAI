using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Projects.Queries.GetProjectById;

public sealed record GetProjectByIdQuery(Guid Id) : IQuery<ProjectView?>;
