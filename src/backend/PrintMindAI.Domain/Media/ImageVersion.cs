namespace PrintMindAI.Domain.Media;

public sealed record ImageVersion(Guid Id, Guid AssetId, ImageVersionKind Kind, string MediaType,
    int Width, int Height, long Bytes, DateTimeOffset CreatedAtUtc);
