namespace PrintMindAI.Domain.Listings;

public sealed class ListingDraft
{
    private ListingDraft()
    {
    }

    public ListingDraft(Guid ownerId, Guid projectId)
    {
        if (ownerId == Guid.Empty || projectId == Guid.Empty)
        {
            throw new ArgumentException("Owner and project required.");
        }

        OwnerId = ownerId;
        ProjectId = projectId;
    }

    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid OwnerId { get; private set; }
    public Guid ProjectId { get; private set; }
    public DateTime UpdatedAtUtc { get; private set; }
    public int Version { get; private set; }

    public ListingRevision Append(int expected, string action, ListingSource source, ListingContent content,
        ListingRevision? previous = null)
    {
        if (expected != Version || source.ProjectId != ProjectId
            || (Version == 0 ? action != "Generate" : previous?.Version != Version || previous.DraftId != Id))
        {
            throw new InvalidOperationException("Stale draft.");
        }

        source.Validate();
        content.Validate();
        var status = action switch
        {
            "Generate" when Version == 0 => ListingStatus.Draft,
            "Regenerate" or "Edit" or "Restore" when Version > 0 => ListingStatus.Draft,
            "Review" when previous?.Status == ListingStatus.Draft => ListingStatus.InReview,
            "Approve" when previous?.Status == ListingStatus.InReview => ListingStatus.Approved,
            _ => throw new InvalidOperationException("Invalid transition.")
        };
        if (status != ListingStatus.Draft && (previous?.Content != content || previous.Source != source
            || string.IsNullOrWhiteSpace(content.Description)))
        {
            throw new InvalidOperationException("Review requires saved content with a description.");
        }

        UpdatedAtUtc = DateTime.UtcNow;
        return new ListingRevision(Id, ++Version, UpdatedAtUtc, action, status, source, content);
    }
}
