namespace PrintMindAI.Domain.Media;

public sealed record ImageExportOptions(string Format, int Quality, int? MaxEdge)
{
    public void Validate()
    {
        if (Format is not ("jpeg" or "png" or "webp") || Quality is < 1 or > 100 || MaxEdge is <= 0 or > 32768)
        {
            throw new ArgumentException("Invalid export parameters.");
        }
    }
}
