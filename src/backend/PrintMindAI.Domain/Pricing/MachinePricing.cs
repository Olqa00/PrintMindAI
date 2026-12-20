namespace PrintMindAI.Domain.Pricing;

internal static class MachinePricing
{
    internal static (decimal? Energy, decimal? Wear) Calculate(CostInput input)
    {
        if (input.Minutes < 0 || input.Watts < 0 || input.Tariff < 0 || input.WearRate < 0)
        {
            throw new ArgumentException("Negative machine inputs.");
        }

        if (input.Minutes == 0)
        {
            return (0, 0);
        }

        var energy = input.Watts == 0 || input.Tariff == 0 ? 0 :
            Money.Round(input.Watts * input.Minutes * input.Tariff / 60000m);
        return (energy, Money.Round(input.Minutes * input.WearRate / 60m));
    }
}
