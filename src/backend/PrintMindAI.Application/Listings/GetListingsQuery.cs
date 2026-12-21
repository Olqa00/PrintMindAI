using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Application.Listings;

public sealed record GetListingsQuery(Guid? DraftId) : IQuery<IReadOnlyList<ListingRevision>>;
