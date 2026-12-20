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
