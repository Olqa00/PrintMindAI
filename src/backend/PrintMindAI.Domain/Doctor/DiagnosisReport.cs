namespace PrintMindAI.Domain.Doctor;

public sealed record DiagnosisReport(
    string Method, string Observation, string[] Hypotheses, string Evidence, string Uncertainty,
    string[] Missing, string[] Checks, string NextAttempt, string? Source);
