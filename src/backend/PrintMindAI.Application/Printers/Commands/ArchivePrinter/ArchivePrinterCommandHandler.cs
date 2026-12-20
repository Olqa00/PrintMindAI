using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Printers.Exceptions;

namespace PrintMindAI.Application.Printers.Commands.ArchivePrinter;

public sealed class ArchivePrinterCommandHandler(
    ICurrentUser user,
    IPrinterRepository repository,
    ILogger<ArchivePrinterCommandHandler> logger) : ICommandHandler<ArchivePrinterCommand, bool>
{
    public async Task<bool> HandleAsync(ArchivePrinterCommand command, CancellationToken token)
    {
        var printer = await repository.FindAsync(user.UserId, command.Id, token);
        if (printer is null)
        {
            logger.LogWarning("Printer {PrinterId} was not found", command.Id);
            return false;
        }

        if (printer.ArchivedAtUtc.HasValue)
        {
            return true;
        }

        printer.Archive();
        try
        {
            await repository.SaveAsync(token);
        }
        catch (PrinterArchivedException)
        {
            // Another request already archived this printer.
            return true;
        }

        logger.LogInformation("Archived printer {PrinterId}", printer.Id);
        return true;
    }
}
