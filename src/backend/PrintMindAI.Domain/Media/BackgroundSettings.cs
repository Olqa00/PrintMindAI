namespace PrintMindAI.Domain.Media;

public sealed record BackgroundSettings(Guid MaskId, int MaskWidth, int MaskHeight, string Style,
    int Variant, Guid? SourceId, DateTimeOffset ApprovedAtUtc)
{
    public void Validate(byte[] mask, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(mask);
        var scale = Math.Min(1d, 2048d / Math.Max(width, height));
        if (MaskId == Guid.Empty || Style is not ("Minimalist" or "Studio" or "Seasonal" or "Lifestyle" or "Custom")
            || Variant is < 0 or > 2 || (Style == "Custom") != SourceId.HasValue || SourceId == Guid.Empty
            || MaskWidth != Math.Max(1, (int)Math.Round(width * scale, MidpointRounding.AwayFromZero))
            || MaskHeight != Math.Max(1, (int)Math.Round(height * scale, MidpointRounding.AwayFromZero))
            || mask.Length != (MaskWidth * MaskHeight + 7) / 8)
        {
            throw new ArgumentException("Invalid background settings.");
        }

        var count = mask.Sum(value => System.Numerics.BitOperations.PopCount((uint)value));
        var bits = MaskWidth * MaskHeight;
        if (count == 0 || count >= bits || (bits % 8 != 0 && (mask[^1] >> (bits % 8)) != 0))
        {
            throw new ArgumentException("Select foreground and background.");
        }
    }
}
