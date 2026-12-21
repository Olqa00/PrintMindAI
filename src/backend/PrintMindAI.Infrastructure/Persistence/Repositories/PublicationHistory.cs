using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Publications;
using PrintMindAI.Domain.Publications;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class PublicationHistory(PrintMindDbContext db) : IPublicationHistory
{
    public async Task AddAsync(PublicationExport export, CancellationToken token)
    {
        if (!await db.ListingDrafts.AnyAsync(d => d.OwnerId == export.OwnerId && d.Id == export.DraftId
            && d.Version == export.Version, token))
        {
            throw new InvalidOperationException("The draft changed. Refresh before exporting.");
        }

        db.PublicationExports.Add(export);
        await db.SaveChangesAsync(token);
    }

    public Task<PublicationExport[]> ListAsync(Guid owner, Guid draftId, CancellationToken token) =>
        db.PublicationExports.AsNoTracking().Where(e => e.OwnerId == owner && e.DraftId == draftId)
            .OrderByDescending(e => e.CreatedAtUtc).ToArrayAsync(token);
}
