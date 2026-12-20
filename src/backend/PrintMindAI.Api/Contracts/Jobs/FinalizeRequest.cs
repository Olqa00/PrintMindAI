using System.Text.Json.Serialization;

namespace PrintMindAI.Api.Contracts.Jobs;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record FinalizeRequest(string Outcome, [property: JsonRequired] int ActualMinutes,
    UsageRequest[] Usage, DateTimeOffset? PrintedAtUtc, [property: JsonRequired] bool DeductStock, bool Confirmed);
