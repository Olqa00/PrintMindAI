using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Jobs.Commands.AdjustStock;

public sealed record AdjustStockCommand(Guid SpoolId, Guid OperationId, decimal DeltaGrams, string Reason) : ICommand<StockMovement>;
