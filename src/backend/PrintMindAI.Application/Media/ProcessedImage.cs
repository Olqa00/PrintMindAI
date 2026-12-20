namespace PrintMindAI.Application.Media;

public sealed record ProcessedImage(string MediaType, int Width, int Height, byte[] Thumbnail,
    int ThumbnailWidth, int ThumbnailHeight);
