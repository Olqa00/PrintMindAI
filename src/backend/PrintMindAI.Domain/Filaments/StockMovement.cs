namespace PrintMindAI.Domain.Filaments;

public sealed record StockMovement(Guid Id, Guid OwnerId, Guid SpoolId, Guid? JobId,
    decimal DeltaGrams, decimal BalanceGrams, string Reason, DateTimeOffset CreatedAtUtc);
