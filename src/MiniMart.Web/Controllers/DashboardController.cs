using Microsoft.AspNetCore.Mvc;
using MiniMart.Application.Dashboard;

namespace MiniMart.Web.Controllers;

public sealed class DashboardController(IDashboardService dashboardService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var overview = await dashboardService.GetOverviewAsync(cancellationToken);

        return View(overview);
    }
}
