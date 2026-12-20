namespace PrintMindAI.Application.Media;

public sealed record ImageLimits(int MaxBytes = 25 * 1024 * 1024, int MaxPixels = 50000000, int MaxFiles = 10);
