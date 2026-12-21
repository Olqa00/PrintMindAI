using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PrintMindAI.Application.Evaluations;

namespace PrintMindAI.Infrastructure.Persistence;

internal sealed class EvaluationHistory(PrintMindDbContext db) : IEvaluationHistory
{
    public async Task<bool> AddAsync(Guid owner, EvaluationResult run, CancellationToken token)
    {
        run.ValidateSynthetic();
        db.Set<EvaluationRecord>().Add(new(owner, run.Id, run.CreatedAtUtc, JsonSerializer.Serialize(run)));
        try
        {
            await db.SaveChangesAsync(token);
            return true;
        }
        catch (DbUpdateException error) when (error.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return false;
        }
    }

    public async Task<EvaluationResult[]> ReadAsync(Guid owner, CancellationToken token)
    {
        var data = await db.Set<EvaluationRecord>().AsNoTracking().Where(r => r.OwnerId == owner)
            .OrderByDescending(r => r.CreatedAtUtc).ThenByDescending(r => r.Id).Take(100)
            .Select(r => r.Json).ToArrayAsync(token);
        return data.Select(json => JsonSerializer.Deserialize<EvaluationResult>(json)!).ToArray();
    }
}
