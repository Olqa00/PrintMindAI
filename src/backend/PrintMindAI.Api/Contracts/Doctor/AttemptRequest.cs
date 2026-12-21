namespace PrintMindAI.Api.Contracts.Doctor;

public sealed record AttemptRequest(
    int ExpectedVersion, string Status, string? Changes, string? Outcome, string? Feedback);
