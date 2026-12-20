using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Api.Contracts.Printers;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record VolumeDto(decimal WidthMm, decimal DepthMm, decimal HeightMm)
{
    public BuildVolume ToDomain()
    {
        return new BuildVolume(WidthMm, DepthMm, HeightMm);
    }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreatePrinterRequest(
    [Required] string Name,
    [Required] string Manufacturer,
    [Required] string Model,
    [Required] VolumeDto BuildVolume,
    decimal? DefaultPowerWatts);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class UpdatePrinterRequest
{
    // Omitted fields keep their values. Only power can be explicitly cleared.
    public string? Name
    {
        get;
        init => field = value ?? throw new JsonException();
    }

    public string? Manufacturer
    {
        get;
        init => field = value ?? throw new JsonException();
    }

    public string? Model
    {
        get;
        init => field = value ?? throw new JsonException();
    }

    public VolumeDto? BuildVolume
    {
        get;
        init => field = value ?? throw new JsonException();
    }

    [JsonIgnore] public bool ChangePower { get; private set; }

    public decimal? DefaultPowerWatts
    {
        get;
        init
        {
            field = value;
            ChangePower = true;
        }
    }
}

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
    public static PrinterResponse From(Printer p)
    {
        return new PrinterResponse(p.Id, p.Name, p.Manufacturer, p.Model,
            new VolumeDto(p.BuildVolume.WidthMm, p.BuildVolume.DepthMm, p.BuildVolume.HeightMm),
            p.DefaultPowerWatts, p.IsArchived, p.CreatedAtUtc, p.UpdatedAtUtc, p.ArchivedAtUtc);
    }
}
