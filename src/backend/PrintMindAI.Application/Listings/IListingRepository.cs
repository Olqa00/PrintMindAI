using PrintMindAI.Domain.Listings;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Application.Listings;

public interface IListingRepository
{
    void Add(ListingDraft draft);
    void Add(ListingRevision revision);
    Task<ListingDraft?> FindAsync(Guid owner, Guid id, CancellationToken token);
    Task<Project?> ProjectAsync(Guid owner, Guid project, Guid? job, Guid[] photos, CancellationToken token);
    Task<IReadOnlyList<ListingRevision>> ReadAsync(Guid owner, Guid? id, CancellationToken token);
}
