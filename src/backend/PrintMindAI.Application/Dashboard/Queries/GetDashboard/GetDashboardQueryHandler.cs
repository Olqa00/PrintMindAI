using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Dashboard.Queries.GetDashboard;

public sealed class GetDashboardQueryHandler(
    ICurrentUser user,
    IDashboardReader reader,
    ILogger<GetDashboardQueryHandler> logger) : IQueryHandler<GetDashboardQuery, DashboardView>
{
    public async Task<DashboardView> HandleAsync(GetDashboardQuery query, CancellationToken token)
    {
        if (query.Currency is not ("PLN" or "EUR" or "USD"))
        {
            throw new ArgumentException("Unsupported currency.");
        }

        var now = DateTimeOffset.UtcNow;
        var view = await reader.ReadAsync(user.UserId, query.Start(now), now, query.Currency, token);
        logger.LogDebug("Read dashboard for {Period} in {Currency}", query.Period, query.Currency);
        return view;
    }
}
