using PrintMindAI.Application.AI;
using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Application.Doctor;

public sealed class SimulatedDiagnosis(IPrintDiagnostician provider)
{
    public async Task<DiagnosisReport> RunAsync(DiagnosisInputData input, CancellationToken token)
    {
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(token);
        limit.CancelAfter(TimeSpan.FromSeconds(2));
        AiResult<DiagnosisResult> result;
        try
        {
            result = await provider.DiagnoseAsync(new(input.PhotoIds[0], input.Settings.Printer,
                input.Settings.Material, input.Symptoms), limit.Token).WaitAsync(limit.Token);
        }
        catch (OperationCanceledException) when (!token.IsCancellationRequested)
        {
            throw new DiagnosisUnavailableException(AiStatus.TimedOut);
        }

        if (result.Status != AiStatus.Succeeded)
        {
            throw new DiagnosisUnavailableException(result.Status);
        }

        if (result.Output?.Observation != input.Symptoms || result.Output.Hypotheses is not { Length: 0 })
        {
            throw new DiagnosisUnavailableException(AiStatus.InvalidResponse);
        }

        var pl = input.Language == "pl";
        return new("Simulated v1", input.Symptoms, [],
            pl ? "Tylko opis użytkownika." : "User report only.",
            pl ? "Symulacja bez analizy zdjęć i rozpoznawania przyczyn." : "Simulation without image analysis or cause detection.",
            [pl ? "Ocena wizualna" : "Visual assessment"],
            [pl ? "Porównaj opis ze zdjęciami." : "Compare the report with the photos."],
            pl ? "Użyj reguł lokalnych po potwierdzeniu objawów." : "Try local rules after verifying symptoms.", null);
    }
}
