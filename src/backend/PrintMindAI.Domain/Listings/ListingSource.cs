namespace PrintMindAI.Domain.Listings;

public sealed record ListingSource(
    Guid ProjectId, Guid? JobId, Guid[] PhotoIds, string Language, string? Author, string? License,
    string? OriginalUrl, string? ModelUrl, ListingContent Facts, string Platform = "MakerWorld",
    string Template = "Simulated v1")
{
    public void Validate()
    {
        if (ProjectId == Guid.Empty || JobId == Guid.Empty || Language is not ("en" or "pl")
            || PhotoIds is not { Length: >= 1 and <= 10 } || PhotoIds.Contains(Guid.Empty)
            || PhotoIds.Distinct().Count() != PhotoIds.Length || Platform != "MakerWorld")
        {
            throw new ArgumentException("Select a project, language and one to ten distinct photos.");
        }

        Facts.Validate();
    }
}
