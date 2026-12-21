using Microsoft.EntityFrameworkCore;
using Npgsql;
using PrintMindAI.Application.Jobs;

namespace PrintMindAI.Infrastructure.Persistence;

internal sealed class UnitOfWork(PrintMindDbContext db) : IUnitOfWork
{
    public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation, CancellationToken token)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(token);
        try
        {
            var result = await operation();
            await db.SaveChangesAsync(token);
            await transaction.CommitAsync(token);
            return result;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new InvalidOperationException("The record changed. Reload and retry.", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            throw new InvalidOperationException("Operation already recorded.", ex);
        }
        finally
        {
            db.ChangeTracker.Clear();
        }
    }
}
