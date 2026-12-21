namespace PrintMindAI.Domain.Doctor;

public sealed record DiagnosisRevision(
    Guid OwnerId, Guid CaseId, int Version, DateTime CreatedAtUtc, string Action, string Status,
    DiagnosisInputData Input, DiagnosisReport Report, string? Changes, string? Outcome, string? Feedback)
{
    public DiagnosisRevision Record(string status, string? changes, string? outcome, string? feedback)
    {
        if (!Enum.GetNames<DiagnosisStatus>().Contains(status) || status == nameof(DiagnosisStatus.Open)
            || new[] { changes, outcome, feedback }.Any(v => v?.Length > 2000 || v?.Contains('\0') == true)
            || (status == nameof(DiagnosisStatus.Retesting) && string.IsNullOrWhiteSpace(changes))
            || (status is "Resolved" or "Unresolved" && string.IsNullOrWhiteSpace(outcome))
            || new[] { changes, outcome, feedback }.All(string.IsNullOrWhiteSpace))
        {
            throw new ArgumentException("Enter changes for a retest or results for a conclusion.");
        }

        return new(OwnerId, CaseId, Version + 1, DateTime.UtcNow, "Update", status,
            Input, Report, changes, outcome, feedback);
    }
}
