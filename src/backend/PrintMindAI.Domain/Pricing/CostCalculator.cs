namespace PrintMindAI.Domain.Pricing;

public static class CostCalculator
{
    public static CostResult Calculate(CostInput input)
    {
        if (input.Currency is not ("PLN" or "EUR" or "USD") || input.Copies <= 0 ||
            input.Materials is not { Length: > 0 and <= 100 } ||
            input.Method is not ("Markup" or "Margin") || input.Percent < 0 ||
            (input.Method == "Margin" && input.Percent >= 100))
        {
            throw new ArgumentException("Check currency, copies, materials and pricing method.");
        }

        var materials = input.Materials.Select(m => MaterialPricing.Calculate(m, input.Currency)).ToArray();
        var (energy, wear) = MachinePricing.Calculate(input);
        var labor = LaborPricing.Calculate(input);
        var missing = new List<string>();
        for (var i = 0; i < materials.Length; i++)
        {
            if (materials[i] == null)
            {
                missing.Add($"Material {i + 1} price");
            }
        }

        if (energy == null)
        {
            missing.Add("Power or tariff");
        }

        if (wear == null)
        {
            missing.Add("Wear rate");
        }

        if (labor == null)
        {
            missing.Add("Labor rate");
        }

        var known = materials.Sum()!.Value + (energy ?? 0) + (wear ?? 0) + (labor ?? 0) + input.Packaging + input.Extras;
        decimal? total = missing.Count == 0 ? known : null;
        var sale = input.Method == "Margin"
            ? total * 100 / (100 - input.Percent)
            : total * (100 + input.Percent) / 100;
        return new CostResult(materials.Select(Money.Round).ToArray(), Money.Round(energy), Money.Round(wear),
            Money.Round(labor), Money.Round(known)!.Value, Money.Round(total / input.Copies),
            Money.Round(sale), Money.Round(sale / input.Copies), missing.ToArray());
    }
}
