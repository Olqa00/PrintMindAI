using System.Text.Json.Serialization;

namespace PrintMindAI.Api.Contracts.Jobs;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record EstimateRequest(Guid SpoolId, decimal EstimatedGrams);
