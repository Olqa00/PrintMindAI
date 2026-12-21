namespace PrintMindAI.Application.AI;

public sealed record AiOperation(
    Guid Id, Guid OwnerId, string Capability, DateTime CreatedAtUtc, long DurationMs, string Mode, string Status);
