using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Filaments;

public sealed class FilamentService(IFilamentRepository repository, ICurrentUser user) : IFilamentService
{
    public async Task<bool> ArchiveAsync(Guid id, CancellationToken token)
    {
        var spool = await GetAsync(id, token);
        if (spool is null)
        {
            return false;
        }

        spool.Archive();
        await repository.SaveAsync(token);
        return true;
    }

    public async Task<FilamentSpool> CreateAsync(decimal initial, decimal remaining,
        SpoolDetails details, CancellationToken token)
    {
        var spool = new FilamentSpool(user.UserId, initial, remaining, details);
        repository.Add(spool);
        await repository.SaveAsync(token);
        return spool;
    }

    public Task<FilamentSpool?> GetAsync(Guid id, CancellationToken token)
    {
        return repository.FindAsync(user.UserId, id, token);
    }

    public Task<IReadOnlyList<FilamentSpool>> ListAsync(bool archived, CancellationToken token)
    {
        return repository.ListAsync(user.UserId, archived, token);
    }

    public async Task<FilamentSpool?> UpdateAsync(Guid id, SpoolDetails details, CancellationToken token)
    {
        var spool = await GetAsync(id, token);
        if (spool is null)
        {
            return null;
        }

        if (spool.ArchivedAtUtc.HasValue)
        {
            throw new SpoolArchivedException();
        }

        spool.Update(details);
        await repository.SaveAsync(token);
        return spool;
    }
}
