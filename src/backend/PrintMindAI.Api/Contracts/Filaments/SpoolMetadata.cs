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
