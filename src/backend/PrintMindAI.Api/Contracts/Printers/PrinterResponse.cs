using PrintMindAI.Application.Printers;

namespace PrintMindAI.Api.Contracts.Printers;

public sealed record PrinterResponse(
    Guid Id,
    string Name,
    string Manufacturer,
    string Model,
    VolumeDto BuildVolume,
    decimal? DefaultPowerWatts,
    bool IsArchived,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? ArchivedAtUtc)
{
    public static PrinterResponse From(PrinterView p)
    {
        return new PrinterResponse(p.Id, p.Name, p.Manufacturer, p.Model,
            new VolumeDto(p.BuildVolume.WidthMm, p.BuildVolume.DepthMm, p.BuildVolume.HeightMm),
            p.DefaultPowerWatts, p.IsArchived, p.CreatedAtUtc, p.UpdatedAtUtc, p.ArchivedAtUtc);
    }
}
