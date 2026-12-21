namespace PrintMindAI.Api.Contracts.Doctor;

public sealed record SettingsRequest(
    string? Printer, string? Material, decimal? NozzleDiameter, decimal? LayerHeight, decimal? NozzleTemperature,
    decimal? BedTemperature, decimal? Speed, decimal? Retraction, decimal? Cooling, decimal? Infill,
    bool? Supports, string? BedType, string? Slicer, string? Drying, string? Context);
