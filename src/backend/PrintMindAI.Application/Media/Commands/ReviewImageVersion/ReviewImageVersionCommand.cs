using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Application.Media.Commands.ReviewImageVersion;

public sealed record ReviewImageVersionCommand(Guid Id, Guid VersionId, bool Approve) : ICommand<bool>;
