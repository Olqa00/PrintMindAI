using PrintMindAI.Domain.Pricing;

namespace PrintMindAI.Api.Contracts.Pricing;

public sealed record SnapshotResponse(Guid Id, DateTimeOffset CreatedAtUtc, CostInput Input, CostResult Result)
{
    public static SnapshotResponse From(CostSnapshot value) =>
        new(value.Id, value.CreatedAtUtc, value.Input, value.Result);
}
