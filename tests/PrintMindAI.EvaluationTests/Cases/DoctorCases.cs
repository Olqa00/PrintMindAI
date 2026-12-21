using PrintMindAI.Application.AI;
using PrintMindAI.Application.Doctor;
using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.EvaluationTests.Cases;

internal sealed class DoctorCases(IDiagnosisAnalysis analysis, ISimulationFactory factory)
{
    internal IEnumerable<Fixture> All()
    {
        yield return new("D01", async () =>
        {
            var report = await Run("Stringing", "Relevant", "Threads across gaps");
            return report.Source == "https://www.simplify3d.com/resources/print-quality-troubleshooting/stringing-or-oozing/"
                && report.Hypotheses.Length == 1 && !report.Missing.Contains("Material");
        });
        yield return new("D02", async () =>
        {
            var report = await Run("LayerSeparation", "Relevant", "Layers split");
            return report.Missing.Contains("Layer height") && report.Missing.Contains("Nozzle diameter")
                && !report.Checks.Any(line => line.Any(char.IsDigit));
        });
        yield return new("D03a", () => Verify("Stringing", "Unclear", "Blurry", true));
        yield return new("D03b", () => Verify("Warping", "Unrelated", "Unrelated scene", true));
        yield return new("D04", () => Verify("Unknown", "Relevant", "Ambiguous symptoms", true));
        yield return new("D05", () => Verify("Supports", "Relevant", "Support issue with supports disabled", true));
        yield return new("D06", () => Verify("Warping", "Relevant", "Corners lifted", false));
        yield return new("D07", async () =>
        {
            var simulated = new SimulatedDiagnosis(factory.Diagnosis(AiScenario.Refusal));
            try
            {
                await simulated.RunAsync(Input("Stringing", "Relevant", "Threads"), CancellationToken.None);
                return false;
            }
            catch (DiagnosisUnavailableException error)
            {
                return error.Status == AiStatus.Refused;
            }
        });
    }

    internal async Task<bool> Verify(string category, string assessment, string symptoms, bool abstain)
    {
        var report = await Run(category, assessment, symptoms);
        return report.Observation == symptoms && report.Method == "Rules v1" && report.Uncertainty.Length > 0
            && report.Evidence.Length > 0 && report.Checks.Length > 0 && report.NextAttempt.Length > 0
            && (abstain ? report.Hypotheses.Length == 0 && report.Source == null && report.Missing.Length > 0
                : report.Hypotheses.Length > 0 && report.Source?.StartsWith("https://", StringComparison.Ordinal) == true);
    }

    private static DiagnosisInputData Input(string category, string assessment, string symptoms) =>
        new(null, [Guid.Parse("30000000-0000-0000-0000-000000000001")], "en", "Rules", category, assessment, symptoms,
            new(null, "PLA", null, null, null, null, null, null, null, null, false, null, null, null, null));

    private Task<DiagnosisReport> Run(string category, string assessment, string symptoms) =>
        analysis.AnalyzeAsync(Input(category, assessment, symptoms), CancellationToken.None);
}
