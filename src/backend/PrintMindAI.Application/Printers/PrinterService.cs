using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Application.Printers;

public sealed class PrinterService(IPrinterRepository repository, ICurrentUser user,
    ILogger<PrinterService> logger) : IPrinterService
{
    public async Task<bool> ArchiveAsync(Guid id, CancellationToken token)
    {
        var printer = await GetAsync(id, token);
        if (printer is null)
        {
            logger.LogWarning("Printer {PrinterId} was not found", id);
            return false;
        }

        if (printer.ArchivedAtUtc.HasValue)
        {
            return true;
        }

        printer.Archive();
        await repository.SaveAsync(token);
        logger.LogInformation("Archived printer {PrinterId}", printer.Id);
        return true;
    }

    public async Task<Printer> CreateAsync(PrinterInput input, CancellationToken token)
    {
        var printer = new Printer(user.UserId, input.Name, input.Manufacturer, input.Model,
            input.Volume, input.Power);
        repository.Add(printer);
        await repository.SaveAsync(token);
        logger.LogInformation("Created printer {PrinterId}", printer.Id);
        return printer;
    }

    public Task<Printer?> GetAsync(Guid id, CancellationToken token)
    {
        logger.LogDebug("Looking up printer {PrinterId}", id);
        return repository.FindAsync(user.UserId, id, token);
    }

    public Task<IReadOnlyList<Printer>> ListAsync(bool archived, CancellationToken token)
    {
        logger.LogDebug("Listing printers with archived flag {Archived}", archived);
        return repository.ListAsync(user.UserId, archived, token);
    }

    public async Task<Printer?> UpdateAsync(Guid id, PrinterChanges changes, CancellationToken token)
    {
        var printer = await GetAsync(id, token);
        if (printer is null)
        {
            logger.LogWarning("Printer {PrinterId} was not found", id);
            return null;
        }

        if (printer.IsArchived)
        {
            logger.LogWarning("Cannot edit archived printer {PrinterId}", id);
            throw new PrinterArchivedException();
        }

        printer.Update(changes.Name ?? printer.Name, changes.Manufacturer ?? printer.Manufacturer,
            changes.Model ?? printer.Model, changes.Volume ?? printer.BuildVolume,
            changes.ChangePower ? changes.Power : printer.DefaultPowerWatts);
        await repository.SaveAsync(token);
        logger.LogInformation("Updated printer {PrinterId}", printer.Id);
        return printer;
    }
}
