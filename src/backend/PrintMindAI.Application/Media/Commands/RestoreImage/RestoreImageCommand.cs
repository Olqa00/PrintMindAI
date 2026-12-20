using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.RestoreImage;

public sealed record RestoreImageCommand(Guid Id) : ICommand<bool>;
