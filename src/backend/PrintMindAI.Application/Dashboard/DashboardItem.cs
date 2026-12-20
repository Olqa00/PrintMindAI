namespace PrintMindAI.Application.Dashboard;

public sealed record DashboardItem(Guid Id, string Name, string Detail, DateTimeOffset UpdatedAtUtc);
