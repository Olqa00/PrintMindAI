using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Api.Contracts.Publications;

public sealed record PublicationResponse(
    Guid Id, DateTime CreatedAtUtc, string Language, string Platform, PublicationRequest Selection)
{
    public static PublicationResponse From(PublicationExport export)
    {
        var settings = export.Settings;
        var photos = settings.Photos.Select(p => new PublicationPhotoRequest(p.Id, p.VersionId)).ToArray();
        return new(export.Id, export.CreatedAtUtc, export.Language, export.Platform,
            new(export.Version, settings.Draft, photos, settings.Options.Format, settings.Options.Quality,
                settings.Options.MaxEdge, settings.Output));
    }
}
