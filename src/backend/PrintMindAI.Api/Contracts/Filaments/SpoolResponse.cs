using PrintMindAI.Application.Filaments;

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
    public static SpoolResponse From(SpoolView s)
    {
        var details = s.Details;
        return new SpoolResponse(s.Id,
            new SpoolMetadata(details.Manufacturer, details.MaterialType, details.ColorName, details.Currency, details.PurchasePrice,
                details.LowStockThresholdGrams,
                details.ProductLine, details.ColorHex, details.StorageLocation, details.OpenedAt),
            s.InitialWeightGrams, s.RemainingWeightGrams, s.RemainingPercentage,
            s.CostPerKilogram is decimal rate ? decimal.Round(rate, 2, MidpointRounding.AwayFromZero) : null,
            s.Stock.ToString().ToLowerInvariant(),
            s.CreatedAtUtc, s.UpdatedAtUtc, s.ArchivedAtUtc);
    }
}
