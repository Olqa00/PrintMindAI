using System.Text.Json;
using System.Text.Json.Serialization;
using PrintMindAI.Application.AI;

namespace PrintMindAI.Infrastructure.AI;

internal static class SimulationResponse
{
    private static readonly JsonSerializerOptions Options = new()
    {
        AllowDuplicateProperties = false,
        MaxDepth = 5,
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static AiResult<T> Read<T>(string json, T fixture) where T : class
    {
        try
        {
            if (json.Length <= 200000 && JsonSerializer.Deserialize<T>(json, Options) is { } output
                && JsonSerializer.Serialize(output) == JsonSerializer.Serialize(fixture)
                && IsValid(output))
            {
                return new(AiStatus.Succeeded, output);
            }
        }
        catch (JsonException)
        {
            // Do not expose raw output or parser diagnostics.
        }

        return new(AiStatus.InvalidResponse, null);
    }

    private static bool IsValid(object value) => value switch
    {
        ListingResult listing => !string.IsNullOrWhiteSpace(listing.Title) && listing.Title.Length <= 160
            && listing.Description?.Length is null or <= 4000,
        DiagnosisResult diagnosis => !string.IsNullOrWhiteSpace(diagnosis.Observation)
            && diagnosis.Observation.Length <= 4000 && diagnosis.Hypotheses.Length == 0,
        _ => false
    };
}
