using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.AI;

public sealed record RecentOperations : IQuery<IReadOnlyList<AiOperation>>;
