namespace PrintMindAI.Domain.Pricing;

internal static class LaborPricing
{
    internal static decimal? Calculate(CostInput input)
    {
        if (input.LaborMinutes < 0 || input.LaborRate < 0 || input.Packaging < 0 || input.Extras < 0 ||
            Money.Round(input.Packaging) != input.Packaging || Money.Round(input.Extras) != input.Extras)
        {
            throw new ArgumentException("Check labor and optional charges.");
        }

        return input.LaborMinutes == 0 ? 0 : Money.Round(input.LaborRate * input.LaborMinutes / 60m);
    }
}
