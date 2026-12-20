using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Printers.Commands.CreatePrinter;

public sealed record CreatePrinterCommand(PrinterInput Input) : ICommand<PrinterView>;
