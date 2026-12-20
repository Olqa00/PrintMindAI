namespace PrintMindAI.Domain.Jobs;

public sealed record ActualUsage(Guid SpoolId, decimal TotalGrams, decimal? ModelGrams = null,
    decimal? SupportGrams = null, decimal? PurgeGrams = null)
{
    public void Validate()
    {
        if (TotalGrams is < 0 or > 1000000000)
        {
            throw new ArgumentException("Invalid total weight.");
        }

        if (ModelGrams == null && SupportGrams == null && PurgeGrams == null)
        {
            return;
        }

        if (ModelGrams is not (>= 0 and <= 1000000000) ||
            SupportGrams is not (>= 0 and <= 1000000000) ||
            PurgeGrams is not (>= 0 and <= 1000000000) ||
            ModelGrams + SupportGrams + PurgeGrams != TotalGrams)
        {
            throw new ArgumentException("The complete breakdown must equal the total.");
        }
    }
}
