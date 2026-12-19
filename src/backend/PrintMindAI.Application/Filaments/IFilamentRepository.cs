using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Filaments;

public interface IFilamentRepository
{
    Task<IReadOnlyList<FilamentSpool>> ListAsync(Guid ownerId, bool archived, CancellationToken token);
    Task<FilamentSpool?> FindAsync(Guid ownerId, Guid id, CancellationToken token);
    void Add(FilamentSpool spool);
    Task SaveAsync(CancellationToken token);
}
