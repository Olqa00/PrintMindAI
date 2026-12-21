using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Application.Listings;

internal sealed class GetListingsHandler(ICurrentUser user, IListingRepository repository)
    : IQueryHandler<GetListingsQuery, IReadOnlyList<ListingRevision>>
{
    public Task<IReadOnlyList<ListingRevision>> HandleAsync(GetListingsQuery query, CancellationToken token) =>
        repository.ReadAsync(user.UserId, query.DraftId, token);
}
