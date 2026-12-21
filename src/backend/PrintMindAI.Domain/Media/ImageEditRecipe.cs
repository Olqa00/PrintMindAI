namespace PrintMindAI.Domain.Media;

public sealed record ImageEditRecipe(ImageCrop Crop, int Width, int Height, int Rotation,
    bool FlipX, bool FlipY, ImageAdjustment Adjustment)
{
    public void Validate(int sourceWidth, int sourceHeight, int maxPixels)
    {
        ArgumentNullException.ThrowIfNull(Adjustment);
        ArgumentNullException.ThrowIfNull(Crop);
        Adjustment.Validate();
        if (Crop.X < 0 || Crop.Y < 0 || Crop.Width <= 0 || Crop.Height <= 0 ||
            Crop.X > sourceWidth - Crop.Width || Crop.Y > sourceHeight - Crop.Height ||
            Rotation is not (0 or 90 or 180 or 270) || Width is <= 0 or > 32768 || Height is <= 0 or > 32768 ||
            (long)Width * Height > maxPixels || (long)Width * Height > (long)sourceWidth * sourceHeight)
        {
            throw new ArgumentException("Invalid crop, rotation or output size.");
        }
    }
}
