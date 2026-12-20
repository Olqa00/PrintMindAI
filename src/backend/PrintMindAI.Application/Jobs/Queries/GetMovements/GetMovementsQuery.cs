using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Jobs.Queries.GetMovements;

public sealed record GetMovementsQuery(Guid SpoolId) : IQuery<StockMovement[]>;
