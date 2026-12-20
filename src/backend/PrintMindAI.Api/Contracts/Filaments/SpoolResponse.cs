using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Api.Contracts.Filaments;

public sealed record SpoolResponse(
    Guid Id,
    SpoolMetadata Details,
    decimal InitialWeightGrams,
    decimal RemainingWeightGrams,
    decimal RemainingPercentage,
    decimal? CostPerKilogram,
    string Stock,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? ArchivedAtUtc)
{
    public static SpoolResponse From(FilamentSpool s)
    {
        return new SpoolResponse(s.Id,
            new SpoolMetadata(s.Manufacturer, s.MaterialType, s.ColorName, s.Currency, s.PurchasePrice,
                s.LowStockThresholdGrams,
                s.ProductLine, s.ColorHex, s.StorageLocation, s.OpenedAt),
            s.InitialWeightGrams, s.RemainingWeightGrams, s.RemainingPercentage,
            s.CostPerKilogram is decimal rate ? decimal.Round(rate, 2, MidpointRounding.AwayFromZero) : null,
            s.IsEmpty ? "empty" : s.IsLowStock ? "low" : "available",
            s.CreatedAtUtc, s.UpdatedAtUtc, s.ArchivedAtUtc);
    }
}
