using PrintMindAI.Domain.Media;

namespace PrintMindAI.Api.Contracts.Media;

public sealed record ImageVersionResponse(Guid Id, string Kind, string MediaType,
    int Width, int Height, long Bytes, DateTimeOffset CreatedAtUtc, ImageEditRecipe? Recipe, string? Status,
    BackgroundSettings? Background = null);
