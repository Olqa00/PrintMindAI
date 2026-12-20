using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Printers.Queries.GetPrinters;

public sealed record GetPrintersQuery(bool Archived) : IQuery<IReadOnlyList<PrinterView>>;
