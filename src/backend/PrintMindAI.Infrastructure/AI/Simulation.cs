using System.Text.Json;
using PrintMindAI.Application.AI;

namespace PrintMindAI.Infrastructure.AI;

internal sealed class Simulation(AiScenario scenario = AiScenario.Success) : IListingGenerator, IPrintDiagnostician
{
    public Task<AiResult<DiagnosisResult>> DiagnoseAsync(DiagnosisInput input, CancellationToken token)
    {
        var result = new DiagnosisResult(input.Symptoms ?? "No reported symptoms", [], ["Visual assessment"]);
        return RespondAsync(result, token);
    }

    public Task<AiResult<ListingResult>> GenerateAsync(ListingInput input, CancellationToken token)
    {
        var result = new ListingResult(input.Title, input.Description, ["Print settings"]);
        return RespondAsync(result, token);
    }

    private async Task<AiResult<T>> RespondAsync<T>(T fixture, CancellationToken token) where T : class
    {
        token.ThrowIfCancellationRequested();
        if (scenario == AiScenario.Refusal)
        {
            return new(AiStatus.Refused, null);
        }

        if (scenario == AiScenario.Timeout)
        {
            await Task.Delay(TimeSpan.FromSeconds(2), token);
            return new(AiStatus.TimedOut, null);
        }

        var json = scenario switch
        {
            AiScenario.InvalidJson => "{",
            AiScenario.InvalidSchema => "{}",
            _ => JsonSerializer.Serialize(fixture)
        };
        return json == JsonSerializer.Serialize(fixture)
            ? new(AiStatus.Succeeded, fixture)
            : new(AiStatus.InvalidResponse, null);
    }
}
