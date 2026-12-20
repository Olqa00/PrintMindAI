namespace PrintMindAI.Domain.Pricing;

public sealed record MaterialCost(decimal Grams, decimal WeightGrams, decimal? Price, string Currency, Guid? SpoolId = null);
