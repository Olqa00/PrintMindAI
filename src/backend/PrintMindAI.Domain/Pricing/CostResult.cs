namespace PrintMindAI.Domain.Pricing;

public sealed record CostResult(decimal?[] Materials, decimal? Energy, decimal? Wear, decimal? Labor,
    decimal KnownCost, decimal? UnitCost, decimal? Sale, decimal? UnitSale, string[] Missing);
