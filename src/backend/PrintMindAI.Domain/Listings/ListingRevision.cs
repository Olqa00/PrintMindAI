namespace PrintMindAI.Domain.Listings;

public sealed record ListingRevision(
    Guid DraftId, int Version, DateTime CreatedAtUtc, string Action, ListingStatus Status,
    ListingSource Source, ListingContent Content);
