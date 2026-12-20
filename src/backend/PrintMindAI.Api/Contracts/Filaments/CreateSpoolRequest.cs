using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PrintMindAI.Api.Contracts.Filaments;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateSpoolRequest(
    [Required] SpoolMetadata Details,
    decimal InitialWeightGrams,
    [Required] decimal? RemainingWeightGrams);
