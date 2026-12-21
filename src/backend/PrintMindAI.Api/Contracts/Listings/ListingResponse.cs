using PrintMindAI.Domain.Listings;

namespace PrintMindAI.Api.Contracts.Listings;

public sealed record ListingResponse(
    Guid DraftId, int Version, string Action, string Status, DateTime CreatedAtUtc, ListingFields Content,
    Guid ProjectId, Guid? JobId, Guid[] PhotoIds, string Language, string Platform, string Template,
    string? Author, string? License, string? OriginalUrl, string? ModelUrl, ListingFields Facts)
{
    public static ListingResponse From(ListingRevision revision)
    {
        var s = revision.Source;
        return new(revision.DraftId, revision.Version, revision.Action, revision.Status.ToString(),
            revision.CreatedAtUtc, ListingFields.From(revision.Content), s.ProjectId, s.JobId, s.PhotoIds,
            s.Language, s.Platform, s.Template, s.Author, s.License, s.OriginalUrl, s.ModelUrl, ListingFields.From(s.Facts));
    }
}
