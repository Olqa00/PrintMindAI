using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Evaluations;

public sealed record GetEvaluations : IQuery<EvaluationResult[]>;
