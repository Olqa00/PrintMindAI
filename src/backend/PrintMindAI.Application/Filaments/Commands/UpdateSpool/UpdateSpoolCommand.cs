using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Filaments.Commands.UpdateSpool;

public sealed record UpdateSpoolCommand(Guid Id, SpoolDetails Details) : ICommand<SpoolView?>;
