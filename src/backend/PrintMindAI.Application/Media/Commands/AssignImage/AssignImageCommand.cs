using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Media.Commands.AssignImage;

public sealed record AssignImageCommand(Guid Id, Guid? ProjectId, Guid? JobId) : ICommand<bool>;
