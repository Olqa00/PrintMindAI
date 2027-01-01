using System.Text.Json.Serialization;

namespace PrintMindAI.Api.Contracts.AI;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SimulationRequest(string Capability, string Scenario);
