using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.AI;

internal sealed class RecentOperationsHandler(ICurrentUser user, IAiHistory history)
    : IQueryHandler<RecentOperations, IReadOnlyList<AiOperation>>
{
    public Task<IReadOnlyList<AiOperation>> HandleAsync(RecentOperations query, CancellationToken token) =>
        history.RecentAsync(user.UserId, token);
}
