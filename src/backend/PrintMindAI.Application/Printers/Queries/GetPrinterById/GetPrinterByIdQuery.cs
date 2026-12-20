using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Printers.Queries.GetPrinterById;

public sealed record GetPrinterByIdQuery(Guid Id) : IQuery<PrinterView?>;
