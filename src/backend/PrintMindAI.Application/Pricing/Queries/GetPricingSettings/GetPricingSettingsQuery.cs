using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Application.Pricing.Queries.GetPricingSettings;

public sealed record GetPricingSettingsQuery() : IQuery<PricingRate[]>;
