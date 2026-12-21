namespace PrintMindAI.Domain.Doctor;

public sealed record PrintSettings(
    string? Printer, string? Material, decimal? NozzleDiameter, decimal? LayerHeight, decimal? NozzleTemperature,
    decimal? BedTemperature, decimal? Speed, decimal? Retraction, decimal? Cooling, decimal? Infill,
    bool? Supports, string? BedType, string? Slicer, string? Drying, string? Context)
{
    public void Validate()
    {
        if (NozzleDiameter is <= 0 or > 100 || LayerHeight is <= 0 or > 100 || Speed is <= 0 or > 100000
            || Retraction is < 0 or > 1000 || NozzleTemperature is < 0 or > 2000 || BedTemperature is < 0 or > 1000
            || Cooling is < 0 or > 100 || Infill is < 0 or > 100 ||
            new[] { Printer, Material, BedType, Slicer, Drying, Context }.Any(v => v?.Length > 2000 || v?.Contains('\0') == true))
        {
            throw new ArgumentException("Invalid reported settings.");
        }
    }
}
