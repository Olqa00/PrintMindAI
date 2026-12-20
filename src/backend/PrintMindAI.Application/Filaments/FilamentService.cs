using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Filaments;

public sealed class FilamentService(IFilamentRepository repository, ICurrentUser user,
    ILogger<FilamentService> logger) : IFilamentService
{
    public async Task<bool> ArchiveAsync(Guid id, CancellationToken token)
    {
        var spool = await GetAsync(id, token);
        if (spool is null)
        {
            logger.LogWarning("Spool {SpoolId} was not found", id);
            return false;
        }

        if (spool.ArchivedAtUtc.HasValue)
        {
            return true;
        }

        spool.Archive();
        await repository.SaveAsync(token);
        logger.LogInformation("Archived spool {SpoolId}", spool.Id);
        return true;
    }

    public async Task<FilamentSpool> CreateAsync(decimal initial, decimal remaining,
        SpoolDetails details, CancellationToken token)
    {
        var spool = new FilamentSpool(user.UserId, initial, remaining, details);
        repository.Add(spool);
        await repository.SaveAsync(token);
        logger.LogInformation("Created spool {SpoolId}", spool.Id);
        return spool;
    }

    public Task<FilamentSpool?> GetAsync(Guid id, CancellationToken token)
    {
        logger.LogDebug("Looking up spool {SpoolId}", id);
        return repository.FindAsync(user.UserId, id, token);
    }

    public Task<IReadOnlyList<FilamentSpool>> ListAsync(bool archived, CancellationToken token)
    {
        logger.LogDebug("Listing spools with archived flag {Archived}", archived);
        return repository.ListAsync(user.UserId, archived, token);
    }

    public async Task<FilamentSpool?> UpdateAsync(Guid id, SpoolDetails details, CancellationToken token)
    {
        var spool = await GetAsync(id, token);
        if (spool is null)
        {
            logger.LogWarning("Spool {SpoolId} was not found", id);
            return null;
        }

        if (spool.ArchivedAtUtc.HasValue)
        {
            logger.LogWarning("Cannot edit archived spool {SpoolId}", id);
            throw new SpoolArchivedException();
        }

        spool.Update(details);
        await repository.SaveAsync(token);
        logger.LogInformation("Updated spool {SpoolId}", spool.Id);
        return spool;
    }
}
