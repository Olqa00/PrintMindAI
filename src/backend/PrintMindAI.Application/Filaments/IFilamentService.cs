using PrintMindAI.Domain.Filaments;

namespace PrintMindAI.Application.Filaments;

public interface IFilamentService
{
    Task<bool> ArchiveAsync(Guid id, CancellationToken token);

    Task<FilamentSpool> CreateAsync(decimal initial, decimal remaining,
        SpoolDetails details, CancellationToken token);

    Task<FilamentSpool?> GetAsync(Guid id, CancellationToken token);

    Task<IReadOnlyList<FilamentSpool>> ListAsync(bool archived, CancellationToken token);

    Task<FilamentSpool?> UpdateAsync(Guid id, SpoolDetails details, CancellationToken token);
}
