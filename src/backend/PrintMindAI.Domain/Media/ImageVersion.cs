namespace PrintMindAI.Domain.Media;

public sealed record ImageVersion(Guid Id, Guid AssetId, ImageVersionKind Kind, string MediaType,
    int Width, int Height, long Bytes, DateTimeOffset CreatedAtUtc)
{
    public BackgroundSettings? Background { get; init; }
    public ImageEditRecipe? Recipe { get; init; }
    public EditStatus? Status { get; private set; }

    public static ImageVersion Composed(Guid assetId, BackgroundSettings settings, int width, int height, long bytes) =>
        new(Guid.NewGuid(), assetId, ImageVersionKind.Edited, "image/png", width, height, bytes, DateTimeOffset.UtcNow)
        { Background = settings, Status = EditStatus.Pending };

    public static ImageVersion Edited(Guid assetId, ImageEditRecipe recipe, long bytes) =>
        new(Guid.NewGuid(), assetId, ImageVersionKind.Edited, "image/png", recipe.Width, recipe.Height,
            bytes, DateTimeOffset.UtcNow)
        { Recipe = recipe, Status = EditStatus.Pending };

    public void Review(bool approve)
    {
        if (Kind != ImageVersionKind.Edited || Status != EditStatus.Pending)
        {
            throw new InvalidOperationException("Only a pending edit can be reviewed.");
        }

        Status = approve ? EditStatus.Approved : EditStatus.Rejected;
    }
}
