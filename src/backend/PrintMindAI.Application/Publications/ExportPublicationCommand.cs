using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Media;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Application.Publications;

public sealed record ExportPublicationCommand(Guid DraftId, int Version, PublicationSettings Settings)
    : ICommand<ImageContent>;
