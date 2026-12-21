using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Evaluations;

public sealed record ImportEvaluation(EvaluationResult Run) : ICommand<bool>;
