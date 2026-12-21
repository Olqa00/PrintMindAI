namespace PrintMindAI.Application.AI;

public sealed record DiagnosisResult(string Observation, string[] Hypotheses, string[] MissingFacts);
