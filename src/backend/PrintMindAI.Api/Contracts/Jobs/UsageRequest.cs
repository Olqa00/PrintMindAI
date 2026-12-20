using System.Text.Json.Serialization;

namespace PrintMindAI.Api.Contracts.Jobs;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record UsageRequest(Guid SpoolId, [property: JsonRequired] decimal TotalGrams,
    decimal? ModelGrams, decimal? SupportGrams, decimal? PurgeGrams);
