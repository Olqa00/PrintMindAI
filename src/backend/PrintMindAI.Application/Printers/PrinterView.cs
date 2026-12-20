using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Application.Printers;

public sealed record PrinterView(
    Guid Id,
    string Name,
    string Manufacturer,
    string Model,
    BuildVolume BuildVolume,
    decimal? DefaultPowerWatts,
    bool IsArchived,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc,
    DateTimeOffset? ArchivedAtUtc)
{
    public static PrinterView From(Printer printer)
    {
        return new PrinterView(printer.Id, printer.Name, printer.Manufacturer, printer.Model,
            printer.BuildVolume, printer.DefaultPowerWatts, printer.IsArchived, printer.CreatedAtUtc,
            printer.UpdatedAtUtc, printer.ArchivedAtUtc);
    }
}
