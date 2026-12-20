using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Printers.Commands.ArchivePrinter;

public sealed record ArchivePrinterCommand(Guid Id) : ICommand<bool>;
