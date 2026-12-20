namespace PrintMindAI.Domain.Pricing;

public sealed record CostInput(string Currency, int Copies, int Minutes, MaterialCost[] Materials,
    decimal? Watts, decimal? Tariff, decimal? WearRate, int LaborMinutes, decimal? LaborRate,
    decimal Packaging, decimal Extras, string Method, decimal Percent, Guid? JobId = null,
    bool Actual = false, Guid? PrinterId = null);
