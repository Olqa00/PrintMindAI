using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Filaments;

public interface IFilamentRepository
{
    void Add(FilamentSpool spool);

    Task<FilamentSpool?> FindAsync(Guid ownerId, Guid id, CancellationToken token);

    Task SaveAsync(CancellationToken token);
}
