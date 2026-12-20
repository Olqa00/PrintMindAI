using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.DeleteImage;

public sealed record DeleteImageCommand(Guid Id, bool Confirmed) : ICommand<bool>;
