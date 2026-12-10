using GiveAid.Services;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Areas.Admin.Controllers;

public class DashboardController : AdminBaseController
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Title"] = "Admin dashboard";
        var model = await _dashboardService.GetAdminDashboardAsync();
        return View(model);
    }
}
