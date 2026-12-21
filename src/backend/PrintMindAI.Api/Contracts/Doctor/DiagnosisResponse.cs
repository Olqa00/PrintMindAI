using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Api.Contracts.Doctor;

public sealed record DiagnosisResponse(
    Guid CaseId, int Version, DateTime CreatedAtUtc, string Action, string Status, DiagnosisInputData Input,
    DiagnosisReport Report, string? Changes, string? Outcome, string? Feedback)
{
    public static DiagnosisResponse From(DiagnosisRevision row) =>
        new(row.CaseId, row.Version, row.CreatedAtUtc, row.Action, row.Status, row.Input, row.Report,
            row.Changes, row.Outcome, row.Feedback);
}
