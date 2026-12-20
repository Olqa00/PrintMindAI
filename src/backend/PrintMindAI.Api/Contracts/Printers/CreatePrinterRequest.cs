using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Api.Contracts.Printers;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreatePrinterRequest(
    [Required] string Name,
    [Required] string Manufacturer,
    [Required] string Model,
    [Required] VolumeDto BuildVolume,
    decimal? DefaultPowerWatts);
