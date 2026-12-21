using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Listings;
using PrintMindAI.Domain.Listings;
using PrintMindAI.Domain.Projects;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class ListingRepository(PrintMindDbContext db) : IListingRepository
{
    public void Add(ListingDraft draft) => db.ListingDrafts.Add(draft);

    public void Add(ListingRevision revision) => db.ListingRevisions.Add(revision);

    public Task<ListingDraft?> FindAsync(Guid owner, Guid id, CancellationToken token) =>
        db.ListingDrafts.SingleOrDefaultAsync(d => d.OwnerId == owner && d.Id == id, token);

    public async Task<Project?> ProjectAsync(Guid owner, Guid project, Guid? job, Guid[] photos, CancellationToken token)
    {
        if (photos.Length is < 1 or > 10 || await db.ImageAssets.CountAsync(p =>
            p.OwnerId == owner && p.ProjectId == project && p.TrashedAtUtc == null && !p.Purging
            && photos.Contains(p.Id), token) != photos.Length)
        {
            return null;
        }

        if (job.HasValue && !await db.PrintJobs.AnyAsync(j =>
            j.OwnerId == owner && j.ProjectId == project && j.Id == job, token))
        {
            return null;
        }

        return await db.Projects.AsNoTracking().SingleOrDefaultAsync(p =>
            p.OwnerId == owner && p.Id == project && p.ArchivedAtUtc == null, token);
    }

    public async Task<IReadOnlyList<ListingRevision>> ReadAsync(Guid owner, Guid? id, CancellationToken token) =>
        await (from draft in db.ListingDrafts.AsNoTracking()
               join revision in db.ListingRevisions.AsNoTracking() on draft.Id equals revision.DraftId
               where draft.OwnerId == owner && (id.HasValue ? draft.Id == id : draft.Version == revision.Version)
               orderby revision.CreatedAtUtc descending, revision.Version descending
               select revision).ToListAsync(token);
}
