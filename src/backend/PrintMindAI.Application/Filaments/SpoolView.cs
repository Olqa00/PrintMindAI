using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Filaments;

public sealed record SpoolView(
    Guid Id,
    SpoolDetails Details,
    decimal InitialWeightGrams,
    decimal RemainingWeightGrams,
    decimal RemainingPercentage,
    decimal? CostPerKilogram,
    SpoolStock Stock,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? ArchivedAtUtc)
{
    public static SpoolView From(FilamentSpool spool)
    {
        var details = new SpoolDetails(spool.Manufacturer, spool.MaterialType, spool.ColorName,
            spool.Currency, spool.PurchasePrice, spool.LowStockThresholdGrams, spool.ProductLine,
            spool.ColorHex, spool.StorageLocation, spool.OpenedAt);
        var stock = spool.IsEmpty ? SpoolStock.Empty : spool.IsLowStock ? SpoolStock.Low : SpoolStock.Available;

        return new SpoolView(spool.Id, details, spool.InitialWeightGrams, spool.RemainingWeightGrams,
            spool.RemainingPercentage, spool.CostPerKilogram, stock, spool.CreatedAtUtc, spool.UpdatedAtUtc,
            spool.ArchivedAtUtc);
    }
}
