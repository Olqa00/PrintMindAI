using System.Text.Json.Serialization;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Api.Contracts.Pricing;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CalculationRequest(string Currency, int Copies, [property: JsonRequired] int Minutes,
    MaterialRequest[] Materials, decimal? Watts, decimal? Tariff, decimal? WearRate,
    int LaborMinutes, decimal? LaborRate, decimal Packaging, decimal Extras, string Method,
    decimal Percent, Guid? JobId, bool Actual, Guid? PrinterId)
{
    public CostInput ToInput()
    {
        if (Materials.Any(m => m == null))
        {
            throw new ArgumentException("Missing material.");
        }

        return new CostInput(Currency, Copies, Minutes,
            Materials.Select(m => new MaterialCost(m.Grams, m.WeightGrams, m.Price, m.Currency, m.SpoolId)).ToArray(),
            Watts, Tariff, WearRate, LaborMinutes, LaborRate, Packaging, Extras, Method, Percent, JobId, Actual, PrinterId);
    }
}
