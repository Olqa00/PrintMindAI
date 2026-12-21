namespace PrintMindAI.Domain.Media;

public sealed record ImageAdjustment(int Brightness, int Contrast, int Saturation, int Temperature)
{
    public void Validate()
    {
        if (Brightness is < -100 or > 100 || Contrast is < -100 or > 100 ||
            Saturation is < -100 or > 100 || Temperature is < -100 or > 100)
        {
            throw new ArgumentException("Adjustments must be between -100 and 100.");
        }
    }
}
