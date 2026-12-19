namespace PrintMindAI.Domain.Printers;

public sealed record BuildVolume
{
    public decimal WidthMm { get; }
    public decimal DepthMm { get; }
    public decimal HeightMm { get; }

    public BuildVolume(decimal widthMm, decimal depthMm, decimal heightMm)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(widthMm);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(depthMm);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(heightMm);
        (WidthMm, DepthMm, HeightMm) = (widthMm, depthMm, heightMm);
    }
}
