using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Projects.Commands.ArchiveProject;

public sealed record ArchiveProjectCommand(Guid Id) : ICommand<bool>;
