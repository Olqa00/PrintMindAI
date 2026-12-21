namespace PrintMindAI.Domain.Doctor;

public sealed record DiagnosisInputData(
    Guid? JobId, Guid[] PhotoIds, string Language, string Mode, string Category, string PhotoAssessment,
    string Symptoms, PrintSettings Settings)
{
    public void Validate()
    {
        if (JobId == Guid.Empty || PhotoIds is not { Length: >= 1 and <= 5 }
            || PhotoIds.Contains(Guid.Empty) || PhotoIds.Distinct().Count() != PhotoIds.Length
            || Language is not ("en" or "pl") || Mode is not ("Rules" or "Simulation")
            || !Enum.GetNames<DefectCategory>().Contains(Category)
            || PhotoAssessment is not ("Relevant" or "Unclear" or "Unrelated" or "Unknown")
            || string.IsNullOrWhiteSpace(Symptoms) || Symptoms.Length > 4000 || Symptoms.Contains('\0'))
        {
            throw new ArgumentException("Invalid case details.");
        }

        ArgumentNullException.ThrowIfNull(Settings);
        Settings.Validate();
    }
}
