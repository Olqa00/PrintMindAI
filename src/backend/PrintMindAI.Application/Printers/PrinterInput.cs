using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Application.Printers;

public sealed record PrinterInput(
    string Name,
    string Manufacturer,
    string Model,
    BuildVolume Volume,
    decimal? Power);
