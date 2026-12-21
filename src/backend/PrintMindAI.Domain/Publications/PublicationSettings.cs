using PrintMindAI.Domain.Listings;
using PrintMindAI.Domain.Media;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Domain.Publications;

public sealed record PublicationSettings(bool Draft, PublicationPhoto[] Photos, ImageExportOptions Options, string Output)
{
    public string Label => Draft ? "DRAFT" : "APPROVED";

    public void Validate(ListingRevision revision, DesignKind design)
    {
        Options.Validate();
        if (Output is not ("zip" or "md" or "txt" or "json" or "tags" or "attribution")
            || Photos is not { Length: <= 10 }
            || Photos.Any(p => p == null || !revision.Source.PhotoIds.Contains(p.Id) || p.VersionId == Guid.Empty)
            || Photos.Select(p => p.Id).Distinct().Count() != Photos.Length)
        {
            throw new ArgumentException("Invalid output or photo selection.");
        }

        if (Draft)
        {
            return;
        }

        var source = revision.Source;
        var link = design == DesignKind.Remix ? source.OriginalUrl : source.ModelUrl ?? source.OriginalUrl;
        if (revision.Status != ListingStatus.Approved || Photos.Length == 0
            || string.IsNullOrWhiteSpace(revision.Content.Title) || string.IsNullOrWhiteSpace(revision.Content.Description)
            || (design != DesignKind.MyDesign && (string.IsNullOrWhiteSpace(source.Author)
                || string.IsNullOrWhiteSpace(source.License) || string.IsNullOrWhiteSpace(link))))
        {
            throw new InvalidOperationException("Approval, cover or attribution missing.");
        }
    }

    public static ImageVersion CheckPhoto(ImageAsset image, Guid project, Guid versionId)
    {
        var version = image.Versions.SingleOrDefault(v => v.Id == versionId);
        if (image.ProjectId != project || image.TrashedAtUtc.HasValue || image.Purging ||
            version is not ({ Kind: ImageVersionKind.Original } or { Kind: ImageVersionKind.Edited, Status: EditStatus.Approved }))
        {
            throw new InvalidOperationException("Photo unavailable or edit unapproved.");
        }

        return version;
    }
}
