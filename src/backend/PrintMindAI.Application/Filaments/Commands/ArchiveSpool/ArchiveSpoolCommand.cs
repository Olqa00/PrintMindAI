using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Filaments.Commands.ArchiveSpool;

public sealed record ArchiveSpoolCommand(Guid Id) : ICommand<bool>;
