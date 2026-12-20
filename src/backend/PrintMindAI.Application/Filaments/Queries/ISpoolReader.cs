namespace PrintMindAI.Application.Filaments.Queries;

public interface ISpoolReader
{
    Task<SpoolView?> FindAsync(Guid ownerId, Guid id, CancellationToken token);

    Task<IReadOnlyList<SpoolView>> ListAsync(Guid ownerId, bool archived, CancellationToken token);
}
