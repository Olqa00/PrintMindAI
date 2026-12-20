namespace PrintMindAI.Domain.Pricing;

public sealed record PricingRate(Guid OwnerId, string Currency, Guid PrinterId, decimal? Tariff, decimal? LaborRate, decimal? WearRate);
