using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Application.Doctor;

public sealed class DiagnosisAnalysis(SimulatedDiagnosis simulation) : IDiagnosisAnalysis
{
    public Task<DiagnosisReport> AnalyzeAsync(DiagnosisInputData input, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        input.Validate();
        return input.Mode == "Simulation" ? simulation.RunAsync(input, token) : Task.FromResult(Evaluate(input));
    }

    private static DiagnosisReport Evaluate(DiagnosisInputData input)
    {
        var pl = input.Language == "pl";
        var s = input.Settings;
        var missing = new List<string>();
        var checks = new List<string>();
        void Need(bool condition, string en, string polish)
        {
            if (condition)
            {
                missing.Add(pl ? polish : en);
            }
        }

        Need(string.IsNullOrWhiteSpace(s.Printer), "Printer", "Drukarka");
        Need(string.IsNullOrWhiteSpace(s.Material), "Material", "Materiał");
        Need(s.NozzleTemperature == null, "Nozzle temperature", "Temperatura dyszy");
        var rule = DefectRule.Find(input.Category, pl);
        Need(rule == null, "Specific symptom", "Konkretny objaw");
        Need(input.PhotoAssessment != "Relevant", "Clear relevant photos", "Wyraźne zdjęcia problemu");
        var supportConflict = input.Category == "Supports" && s.Supports == false;
        Need(supportConflict, "Confirm support use", "Potwierdzenie użycia podpór");
        if (rule == null || input.PhotoAssessment != "Relevant" || supportConflict)
        {
            return new("Rules v1", input.Symptoms, [],
                pl ? "Dane zgłoszenia są niewystarczające." : "Insufficient reported evidence.",
                pl ? "Brak podstaw do hipotezy. Zdjęcia nie są analizowane." : "No hypothesis. Photos are not analyzed.",
                missing.ToArray(), [pl ? "Sprawdź kategorię i zgodność zdjęć z opisem." : "Verify the category and photo relevance."],
                pl ? "Uzupełnij dane przed ponowną analizą." : "Complete the evidence before reanalysis.", null);
        }

        checks.Add(rule.Check);
        switch (input.Category)
        {
            case "Stringing":
                Need(s.Retraction == null, "Retraction", "Retrakcja");
                if (s.Retraction == 0)
                {
                    checks.Add(pl ? "Podano zerową retrakcję. Sprawdź, czy to zamierzone." :
                        "Zero retraction reported. Verify that this is intentional.");
                }

                break;
            case "LayerSeparation":
                Need(s.LayerHeight == null, "Layer height", "Wysokość warstwy");
                Need(s.NozzleDiameter == null, "Nozzle diameter", "Średnica dyszy");
                if (s.LayerHeight >= s.NozzleDiameter)
                {
                    checks.Add(pl ? "Podana warstwa jest co najmniej tak wysoka jak średnica dyszy. Zweryfikuj dane." :
                        "Reported layer height is at least the nozzle diameter. Verify the values.");
                }

                break;
            case "PoorBedAdhesion":
            case "Warping":
            case "ElephantFoot":
                Need(s.BedTemperature == null, "Bed temperature", "Temperatura stołu");
                Need(string.IsNullOrWhiteSpace(s.BedType), "Bed type", "Typ płyty");
                break;
            case "Bridging":
                Need(s.Cooling == null, "Cooling", "Chłodzenie");
                break;
            case "LayerShifting":
                Need(s.Speed == null, "Speed", "Prędkość");
                break;
            case "Supports":
                Need(s.Supports == null, "Supports", "Podpory");
                break;
        }

        return new("Rules v1", input.Symptoms, [rule.Cause],
            pl ? "Podstawą jest kategoria wybrana przez użytkownika." : "Based on the user-selected category.",
            pl ? "Hipoteza bez analizy zdjęć. Możliwe są inne przyczyny." :
                "Hypothesis only. No photo analysis. Other causes are possible.",
            missing.ToArray(), checks.ToArray(),
            pl ? "Po weryfikacji zmień jeden parametr w zakresie zalecanym przez producenta i zapisz wynik." :
                "After verification, test one change within manufacturer guidance and record the result.", rule.Source);
    }
}
