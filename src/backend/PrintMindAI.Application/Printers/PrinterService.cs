using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Domain.Printers;

namespace PrintMindAI.Application.Printers;

public sealed record PrinterInput(
    string Name,
    string Manufacturer,
    string Model,
    BuildVolume Volume,
    decimal? Power);

public sealed record PrinterChanges(
    string? Name,
    string? Manufacturer,
    string? Model,
    BuildVolume? Volume,
    bool ChangePower,
    decimal? Power);

public sealed class PrinterService(IPrinterRepository repository, ICurrentUser user)
{
    public Task<IReadOnlyList<Printer>> ListAsync(bool archived, CancellationToken token)
    {
        return repository.ListAsync(user.UserId, archived, token);
    }

    public Task<Printer?> GetAsync(Guid id, CancellationToken token)
    {
        return repository.FindAsync(user.UserId, id, token);
    }

    public async Task<Printer> CreateAsync(PrinterInput input, CancellationToken token)
    {
        var printer = new Printer(user.UserId, input.Name, input.Manufacturer, input.Model,
            input.Volume, input.Power);
        repository.Add(printer);
        await repository.SaveAsync(token);
        return printer;
    }

    public async Task<Printer?> UpdateAsync(Guid id, PrinterChanges changes, CancellationToken token)
    {
        var printer = await GetAsync(id, token);
        if (printer is null) return null;
        if (printer.IsArchived) throw new PrinterArchivedException();
        printer.Update(changes.Name ?? printer.Name, changes.Manufacturer ?? printer.Manufacturer,
            changes.Model ?? printer.Model, changes.Volume ?? printer.BuildVolume,
            changes.ChangePower ? changes.Power : printer.DefaultPowerWatts);
        await repository.SaveAsync(token);
        return printer;
    }

    public async Task<bool> ArchiveAsync(Guid id, CancellationToken token)
    {
        var printer = await GetAsync(id, token);
        if (printer is null) return false;
        printer.Archive();
        await repository.SaveAsync(token);
        return true;
    }
}

public sealed class PrinterArchivedException : Exception
{
}
