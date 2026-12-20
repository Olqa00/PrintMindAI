using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Projects.Queries.GetProjects;

public sealed class GetProjectsQueryHandler(
    ICurrentUser user,
    ILogger<GetProjectsQueryHandler> logger,
    IProjectReader reader) : IQueryHandler<GetProjectsQuery, IReadOnlyList<ProjectView>>
{
    public Task<IReadOnlyList<ProjectView>> HandleAsync(GetProjectsQuery query, CancellationToken token)
    {
        logger.LogDebug("Listing projects with archived flag {Archived}", query.Archived);
        return reader.ListAsync(user.UserId, query.Archived, token);
    }
}
