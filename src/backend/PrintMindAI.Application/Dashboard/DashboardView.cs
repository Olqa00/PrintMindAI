namespace PrintMindAI.Application.Dashboard;

public sealed record DashboardView(DashboardCatalog Catalog, DashboardSummary Summary,
    PrintActivity[] Activity, DashboardItem[] Printing, DashboardItem[] Recent);
