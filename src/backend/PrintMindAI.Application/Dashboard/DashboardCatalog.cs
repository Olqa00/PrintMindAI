namespace PrintMindAI.Application.Dashboard;

public sealed record DashboardCatalog(int ActiveProjects, decimal RemainingGrams,
    DashboardItem[] Alerts, DashboardItem[] Printers, DashboardItem[] Projects);
