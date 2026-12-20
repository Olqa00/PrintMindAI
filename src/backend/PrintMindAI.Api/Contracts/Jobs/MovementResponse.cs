using PrintMindAI.Domain.Filaments;
using PrintMindAI.Domain.Jobs;

namespace PrintMindAI.Api.Contracts.Jobs;

public sealed record MovementResponse(Guid Id, Guid? JobId, decimal DeltaGrams, decimal BalanceGrams,
    string Reason, DateTimeOffset CreatedAtUtc)
{
    public static MovementResponse From(StockMovement movement) =>
        new(movement.Id, movement.JobId, movement.DeltaGrams, movement.BalanceGrams, movement.Reason, movement.CreatedAtUtc);
}
