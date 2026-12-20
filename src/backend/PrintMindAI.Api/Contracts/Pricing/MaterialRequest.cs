using System.Text.Json.Serialization;

namespace PrintMindAI.Api.Contracts.Pricing;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record MaterialRequest([property: JsonRequired] decimal Grams, decimal WeightGrams,
    decimal? Price, string Currency, Guid? SpoolId);
