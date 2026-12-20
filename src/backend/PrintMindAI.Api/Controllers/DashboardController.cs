using Microsoft.AspNetCore.Mvc;
using PrintMindAI.Api.Contracts.Dashboard;
using PrintMindAI.Application.Abstractions.Messaging;
using PrintMindAI.Application.Dashboard;
using PrintMindAI.Application.Dashboard.Queries.GetDashboard;

namespace PrintMindAI.Api.Controllers;

[ApiController]
[Route("api/v1/dashboard")]
public sealed class DashboardController(IQueryHandler<GetDashboardQuery, DashboardView> handler) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DashboardResponse>> Get(CancellationToken token,
        [FromQuery] string period = "30d", [FromQuery] string currency = "PLN")
    {
        try
        {
            var view = await handler.HandleAsync(new GetDashboardQuery(period, currency), token);
            return new DashboardResponse(view.Activity, view.Catalog, view.Printing, view.Recent, view.Summary);
        }
        catch (ArgumentException)
        {
            return Problem(statusCode: 400, title: "Check dashboard period and currency.");
        }
    }
}
