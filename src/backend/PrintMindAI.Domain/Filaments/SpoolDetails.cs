namespace PrintMindAI.Domain.Filaments;

public sealed record SpoolDetails(
    string Manufacturer,
    string MaterialType,
    string ColorName,
    string Currency = "PLN",
    decimal? PurchasePrice = null,
    decimal? LowStockThresholdGrams = null,
    string? ProductLine = null,
    string? ColorHex = null,
    string? StorageLocation = null,
    DateOnly? OpenedAt = null);
