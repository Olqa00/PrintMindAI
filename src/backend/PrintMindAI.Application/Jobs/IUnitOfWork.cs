namespace PrintMindAI.Application.Jobs;

public interface IUnitOfWork
{
    Task<T> ExecuteAsync<T>(Func<Task<T>> operation, CancellationToken token);
}
