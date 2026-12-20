using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Filaments.Queries.GetSpools;

public sealed record GetSpoolsQuery(bool Archived) : IQuery<SpoolInventory>;
