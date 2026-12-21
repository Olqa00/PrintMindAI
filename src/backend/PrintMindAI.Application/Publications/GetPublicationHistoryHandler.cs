using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Application.Publications;

internal sealed class GetPublicationHistoryHandler(ICurrentUser user, IPublicationHistory history)
    : IQueryHandler<GetPublicationHistoryQuery, PublicationExport[]>
{
    public Task<PublicationExport[]> HandleAsync(GetPublicationHistoryQuery query, CancellationToken token) =>
        history.ListAsync(user.UserId, query.DraftId, token);
}
