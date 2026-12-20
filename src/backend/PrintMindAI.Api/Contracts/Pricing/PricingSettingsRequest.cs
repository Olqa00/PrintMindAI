using System.Text.Json.Serialization;

namespace PrintMindAI.Api.Contracts.Pricing;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record PricingSettingsRequest(string Currency, Guid? PrinterId, decimal? Tariff,
    decimal? LaborRate, decimal? WearRate);
