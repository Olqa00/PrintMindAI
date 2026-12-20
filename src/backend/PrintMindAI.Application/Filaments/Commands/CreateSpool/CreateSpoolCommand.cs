using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Filaments.Commands.CreateSpool;

public sealed record CreateSpoolCommand(
    decimal InitialWeightGrams,
    decimal RemainingWeightGrams,
    SpoolDetails Details) : ICommand<SpoolView>;
