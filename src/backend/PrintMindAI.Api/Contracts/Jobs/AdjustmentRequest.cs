using System.Text.Json.Serialization;

namespace PrintMindAI.Api.Contracts.Jobs;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AdjustmentRequest(Guid OperationId, decimal DeltaGrams, string Reason, bool Confirmed);
