namespace PrintMindAI.Domain.Pricing;

internal static class MaterialPricing
{
    internal static decimal? Calculate(MaterialCost item, string currency)
    {
        if (item == null || item.Grams < 0 || item.WeightGrams <= 0 || item.Price < 0 || item.Currency != currency)
        {
            throw new ArgumentException("Check material weights, prices and currency.");
        }

        return item.Grams == 0 ? 0 : Money.Round(item.Price * item.Grams / item.WeightGrams);
    }
}
