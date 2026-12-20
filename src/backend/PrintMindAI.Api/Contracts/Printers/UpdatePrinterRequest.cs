using System.Text.Json;
using System.Text.Json.Serialization;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Api.Contracts.Printers;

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
