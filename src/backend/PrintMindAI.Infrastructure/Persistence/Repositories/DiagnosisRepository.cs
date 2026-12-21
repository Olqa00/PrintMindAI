using Microsoft.EntityFrameworkCore;
using PrintMindAI.Application.Doctor;
using PrintMindAI.Domain.Doctor;

namespace PrintMindAI.Infrastructure.Persistence.Repositories;

internal sealed class DiagnosisRepository(PrintMindDbContext db) : IDiagnosisRepository
{
    public void Add(DiagnosisRevision revision) => db.DiagnosisRevisions.Add(revision);

    public async Task CheckLinksAsync(Guid owner, DiagnosisInputData input, CancellationToken token)
    {
        var images = db.ImageAssets.Where(p => p.OwnerId == owner && input.PhotoIds.Contains(p.Id)
            && p.TrashedAtUtc == null && !p.Purging);
        if (input.JobId is { } jobId)
        {
            var project = await db.PrintJobs.Where(j => j.OwnerId == owner && j.Id == jobId)
                .Select(j => (Guid?)j.ProjectId).SingleOrDefaultAsync(token) ?? throw new KeyNotFoundException();
            images = images.Where(p => (p.ProjectId == null || p.ProjectId == project)
                && (p.JobId == null || p.JobId == jobId));
        }

        if (await images.CountAsync(token) != input.PhotoIds.Length)
        {
            throw new KeyNotFoundException();
        }
    }

    public Task<DiagnosisRevision[]> ReadAsync(Guid owner, Guid? id, CancellationToken token)
    {
        var rows = db.DiagnosisRevisions.AsNoTracking().Where(r => r.OwnerId == owner);
        var selected = id.HasValue ? rows.Where(r => r.CaseId == id)
            : rows.Where(r => !rows.Any(next => next.CaseId == r.CaseId && next.Version > r.Version));
        return selected.OrderByDescending(r => r.Version).ToArrayAsync(token);
    }
}
