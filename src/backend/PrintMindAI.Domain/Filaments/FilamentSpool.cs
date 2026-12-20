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

public sealed class FilamentSpool
{
    private FilamentSpool()
    {
    }

    public FilamentSpool(Guid ownerId, decimal initial, decimal remaining, SpoolDetails details)
    {
        if (ownerId == Guid.Empty) throw new ArgumentException("Owner is required.", nameof(ownerId));
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initial);
        ArgumentOutOfRangeException.ThrowIfNegative(remaining);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(remaining, initial);
        Id = Guid.NewGuid();
        OwnerId = ownerId;
        InitialWeightGrams = initial;
        RemainingWeightGrams = remaining;
        Update(details);
        CreatedAtUtc = UpdatedAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid OwnerId { get; private set; }
    public string Manufacturer { get; private set; } = null!;
    public string MaterialType { get; private set; } = null!;
    public string ColorName { get; private set; } = null!;
    public string? ProductLine { get; private set; }
    public string? ColorHex { get; private set; }
    public string? StorageLocation { get; private set; }
    public DateOnly? OpenedAt { get; private set; }
    public string Currency { get; private set; } = null!;
    public decimal? PurchasePrice { get; private set; }
    public decimal InitialWeightGrams { get; }
    public decimal RemainingWeightGrams { get; }
    public decimal LowStockThresholdGrams { get; private set; }
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }
    public DateTimeOffset? ArchivedAtUtc { get; private set; }

    public bool IsEmpty => RemainingWeightGrams == 0;
    public bool IsLowStock => RemainingWeightGrams <= LowStockThresholdGrams;
    public decimal RemainingPercentage => RemainingWeightGrams / InitialWeightGrams * 100m;
    public decimal? CostPerKilogram => PurchasePrice * 1000m / InitialWeightGrams;

    private static string? Optional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }

    public void Update(SpoolDetails details)
    {
        if (ArchivedAtUtc.HasValue) throw new InvalidOperationException("Archived spools are read-only.");
        ArgumentException.ThrowIfNullOrWhiteSpace(details.Manufacturer);
        ArgumentException.ThrowIfNullOrWhiteSpace(details.MaterialType);
        ArgumentException.ThrowIfNullOrWhiteSpace(details.ColorName);
        if (details.Currency is not ("PLN" or "EUR" or "USD"))
            throw new ArgumentException("Unsupported currency.", nameof(details.Currency));
        if (details.PurchasePrice is decimal price)
        {
            if (price < 0 || decimal.Round(price, 2) != price)
                throw new ArgumentOutOfRangeException(nameof(details.PurchasePrice));
            try
            {
                _ = price * 1000m / InitialWeightGrams;
            }
            catch (OverflowException)
            {
                throw new ArgumentOutOfRangeException(nameof(details.PurchasePrice));
            }
        }

        var threshold = details.LowStockThresholdGrams ?? InitialWeightGrams * .2m;
        if (threshold < 0 || threshold > InitialWeightGrams)
            throw new ArgumentOutOfRangeException(nameof(details.LowStockThresholdGrams));
        var hex = Optional(details.ColorHex);
        if (hex != null && (hex.Length != 7 || hex[0] != '#' || !hex.Skip(1).All(Uri.IsHexDigit)))
            throw new ArgumentException("Expected #RRGGBB.", nameof(details.ColorHex));

        Manufacturer = details.Manufacturer.Trim();
        MaterialType = details.MaterialType.Trim();
        ProductLine = Optional(details.ProductLine);
        ColorName = details.ColorName.Trim();
        ColorHex = hex?.ToUpperInvariant();
        StorageLocation = Optional(details.StorageLocation);
        OpenedAt = details.OpenedAt;
        PurchasePrice = details.PurchasePrice;
        Currency = details.Currency;
        LowStockThresholdGrams = threshold;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }

    public void Archive()
    {
        if (ArchivedAtUtc.HasValue) return;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
        ArchivedAtUtc = UpdatedAtUtc;
    }
}
