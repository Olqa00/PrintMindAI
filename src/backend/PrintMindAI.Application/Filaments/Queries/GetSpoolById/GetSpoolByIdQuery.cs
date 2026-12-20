using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Filaments.Queries.GetSpoolById;

public sealed record GetSpoolByIdQuery(Guid Id) : IQuery<SpoolView?>;
