namespace PrintMindAI.Api.Contracts.Publications;

public sealed record PublicationRequest(
    int Version, bool Draft, PublicationPhotoRequest[] Photos, string Format, int Quality, int? MaxEdge,
    string Output);
