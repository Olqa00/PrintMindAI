using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.SetCoverImage;

public sealed record SetCoverImageCommand(Guid Id) : ICommand<bool>;
