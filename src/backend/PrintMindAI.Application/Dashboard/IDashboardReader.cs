namespace PrintMindAI.Application.Dashboard;

public interface IDashboardReader
{
    Task<DashboardView> ReadAsync(Guid owner, DateTimeOffset? start, DateTimeOffset now,
        string currency, CancellationToken token);
}
