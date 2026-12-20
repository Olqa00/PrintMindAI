using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Projects.Queries.GetProjectById;

public sealed class GetProjectByIdQueryHandler(
    ICurrentUser user,
    ILogger<GetProjectByIdQueryHandler> logger,
    IProjectReader reader) : IQueryHandler<GetProjectByIdQuery, ProjectView?>
{
    public Task<ProjectView?> HandleAsync(GetProjectByIdQuery query, CancellationToken token)
    {
        logger.LogDebug("Looking up project {ProjectId}", query.Id);
        return reader.FindAsync(user.UserId, query.Id, token);
    }
}
