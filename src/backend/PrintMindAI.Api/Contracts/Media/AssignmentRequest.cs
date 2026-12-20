using System.Text.Json.Serialization;

namespace PrintMindAI.Api.Contracts.Media;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AssignmentRequest(Guid? ProjectId, Guid? JobId);
