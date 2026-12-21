namespace PrintMindAI.Api.Contracts.Doctor;

public sealed record AnalysisRequest(
    int ExpectedVersion, Guid? JobId, Guid[] PhotoIds, string Language, string Mode,
    string Category, string PhotoAssessment, string Symptoms, SettingsRequest Settings);
