namespace PrintMindAI.Domain.Printers;

public sealed class Printer
{
    private Printer()
    {
    }

    public Printer(Guid ownerId, string name, string manufacturer, string model,
        BuildVolume volume, decimal? power)
    {
        if (ownerId == Guid.Empty)
        {
            throw new ArgumentException("Owner is required.", nameof(ownerId));
        }

        Id = Guid.NewGuid();
        OwnerId = ownerId;
        Update(name, manufacturer, model, volume, power);
        CreatedAtUtc = UpdatedAtUtc;
    }

    public DateTimeOffset? ArchivedAtUtc { get; private set; }
    public BuildVolume BuildVolume { get; private set; } = null!;
    public DateTimeOffset CreatedAtUtc { get; private set; }
    public decimal? DefaultPowerWatts { get; private set; }
    public Guid Id { get; private set; }
    public bool IsArchived => ArchivedAtUtc.HasValue;
    public string Manufacturer { get; private set; } = null!;
    public string Model { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public Guid OwnerId { get; private set; }
    public DateTimeOffset UpdatedAtUtc { get; private set; }

    public void Archive()
    {
        if (IsArchived)
        {
            return;
        }

        UpdatedAtUtc = DateTimeOffset.UtcNow;
        ArchivedAtUtc = UpdatedAtUtc;
    }

    public void Update(string name, string manufacturer, string model, BuildVolume volume, decimal? power)
    {
        if (IsArchived)
        {
            throw new InvalidOperationException("Archived printers are read-only.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(manufacturer);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        ArgumentNullException.ThrowIfNull(volume);
        if (power is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(power));
        }

        Name = name.Trim();
        Manufacturer = manufacturer.Trim();
        Model = model.Trim();
        BuildVolume = volume;
        DefaultPowerWatts = power;
        UpdatedAtUtc = DateTimeOffset.UtcNow;
    }
}
