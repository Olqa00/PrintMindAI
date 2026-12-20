using PrintMindAI.Application.Dashboard;

namespace PrintMindAI.Api.Contracts.Dashboard;

public sealed record DashboardResponse(PrintActivity[] Activity, DashboardCatalog Catalog,
    DashboardItem[] Printing, DashboardItem[] Recent, DashboardSummary Summary);
