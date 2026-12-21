namespace PrintMindAI.Application.AI;

public sealed record DiagnosisInput(Guid? PhotoId, string? Printer, string? Material, string? Symptoms);
