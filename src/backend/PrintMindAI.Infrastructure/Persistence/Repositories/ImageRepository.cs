using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Media;
using PrintMindAI.Domain.Media;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class ImageRepository(PrintMindDbContext db, ILogger<ImageRepository> logger) : IImageRepository
{
    public Task AddAsync(ImageAsset asset, CancellationToken token)
    {
        db.ImageAssets.Add(asset);
        return SaveAsync(asset, token);
    }

    public async Task CheckLinksAsync(Guid owner, Guid? projectId, Guid? jobId, CancellationToken token)
    {
        if ((projectId != null && !await db.Projects.AnyAsync(p =>
                p.Id == projectId && p.OwnerId == owner && p.ArchivedAtUtc == null, token)) ||
            (jobId != null && !await db.PrintJobs.AnyAsync(j =>
                j.Id == jobId && j.OwnerId == owner && j.ProjectId == projectId, token)))
        {
            throw new KeyNotFoundException();
        }
    }

    public async Task<ImageAsset> GetAsync(Guid owner, Guid id, CancellationToken token) =>
        await db.ImageAssets.Include(a => a.Versions)
            .SingleOrDefaultAsync(a => a.OwnerId == owner && a.Id == id, token) ?? throw new KeyNotFoundException();

    public Task<ImageAsset[]> ListAsync(Guid owner, bool trash, CancellationToken token) =>
        db.ImageAssets.AsNoTracking().Include(a => a.Versions)
            .Where(a => a.OwnerId == owner && (a.TrashedAtUtc != null) == trash)
            .OrderByDescending(a => a.CreatedAtUtc).ThenBy(a => a.Id).ToArrayAsync(token);

    public Task RemoveAsync(ImageAsset asset, CancellationToken token)
    {
        db.ImageAssets.Remove(asset);
        return SaveAsync(asset, token);
    }

    public async Task SaveAsync(ImageAsset asset, CancellationToken token)
    {
        try
        {
            await db.SaveChangesAsync(token);
            logger.LogInformation("Saved image changes for {AssetId}", asset.Id);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new InvalidOperationException("Image changed. Refresh the library.", ex);
        }
    }
}
