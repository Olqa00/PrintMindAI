namespace PrintMindAI.Domain.Publications;

public sealed record PublicationExport(
    Guid Id, Guid OwnerId, Guid DraftId, int Version, DateTime CreatedAtUtc,
    string Language, string Platform, PublicationSettings Settings);
