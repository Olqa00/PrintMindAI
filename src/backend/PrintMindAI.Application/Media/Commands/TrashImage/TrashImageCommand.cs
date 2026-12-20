using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.TrashImage;

public sealed record TrashImageCommand(Guid Id) : ICommand<bool>;
