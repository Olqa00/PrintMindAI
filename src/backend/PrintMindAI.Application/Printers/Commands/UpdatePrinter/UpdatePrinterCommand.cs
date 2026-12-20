using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Printers.Commands.UpdatePrinter;

public sealed record UpdatePrinterCommand(Guid Id, PrinterChanges Changes) : ICommand<PrinterView?>;
