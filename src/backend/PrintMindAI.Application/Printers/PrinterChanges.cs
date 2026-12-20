using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Application.Printers;

public sealed record PrinterChanges(
    string? Name,
    string? Manufacturer,
    string? Model,
    BuildVolume? Volume,
    bool ChangePower,
    decimal? Power);
