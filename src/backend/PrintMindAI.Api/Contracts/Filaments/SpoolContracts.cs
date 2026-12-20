using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Api.Contracts.Filaments;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SpoolMetadata(
    [Required] string Manufacturer,
    [Required] string MaterialType,
    [Required] string ColorName,
    string Currency = "PLN",
    decimal? PurchasePrice = null,
    decimal? LowStockThresholdGrams = null,
    string? ProductLine = null,
    string? ColorHex = null,
    string? StorageLocation = null,
    DateOnly? OpenedAt = null)
{
    public SpoolDetails ToDomain()
    {
        return new SpoolDetails(Manufacturer, MaterialType, ColorName, Currency, PurchasePrice,
            LowStockThresholdGrams, ProductLine, ColorHex, StorageLocation, OpenedAt);
    }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateSpoolRequest(
    [Required] SpoolMetadata Details,
    decimal InitialWeightGrams,
    [Required] decimal? RemainingWeightGrams);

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

public sealed record SpoolList(SpoolResponse[] Items, decimal RemainingGrams, int LowCount, int EmptyCount);
