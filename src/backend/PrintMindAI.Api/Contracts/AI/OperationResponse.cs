using PrintMindAI.Application.AI;

namespace PrintMindAI.Api.Contracts.AI;

public sealed record OperationResponse(
    Guid Id, string Capability, DateTime CreatedAtUtc, long DurationMs, string Mode, string Status)
{
    public static OperationResponse From(AiOperation operation) => new(operation.Id, operation.Capability,
        operation.CreatedAtUtc, operation.DurationMs, operation.Mode, operation.Status);
}
