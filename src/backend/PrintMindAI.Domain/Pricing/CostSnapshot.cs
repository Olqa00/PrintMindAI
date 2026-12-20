namespace PrintMindAI.Domain.Pricing;

public sealed record CostSnapshot(Guid Id, Guid OwnerId, DateTimeOffset CreatedAtUtc, CostInput Input, CostResult Result);
