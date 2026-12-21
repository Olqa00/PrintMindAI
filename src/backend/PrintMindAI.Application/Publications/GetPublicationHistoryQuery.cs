using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Application.Publications;

public sealed record GetPublicationHistoryQuery(Guid DraftId) : IQuery<PublicationExport[]>;
