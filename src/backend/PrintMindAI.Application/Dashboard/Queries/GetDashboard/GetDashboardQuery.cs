using Microsoft.Extensions.Logging;
using PrintMindAI.Application.Abstractions.Identity;
using PrintMindAI.Application.Abstractions.Messaging;

namespace PrintMindAI.Application.Dashboard.Queries.GetDashboard;

public sealed record GetDashboardQuery(string Period, string Currency) : IQuery<DashboardView>
{
    public DateTimeOffset? Start(DateTimeOffset now)
    {
        var today = new DateTimeOffset(now.UtcDateTime.Date, TimeSpan.Zero);
        return Period switch
        {
            "7d" => today.AddDays(-6),
            "30d" => today.AddDays(-29),
            "90d" => today.AddDays(-89),
            "month" => today.AddDays(1 - today.Day),
            "all" => null,
            _ => throw new ArgumentException("Unsupported period.")
        };
    }
}
