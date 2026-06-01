using System.Diagnostics;
using GymManagementSystem.BLL.Services;
using GymManagementSystem.PL.Mapping;
using GymManagementSystem.PL.Models;
using GymManagementSystem.PL.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.PL.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IDashboardService _dashboardService;

    public HomeController(ILogger<HomeController> logger, IDashboardService dashboardService)
    {
        _logger = logger;
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var dashboard = await _dashboardService.GetDashboardAsync();
            return View(dashboard.ToViewModel());
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Dashboard could not be loaded.");
            ViewBag.DatabaseWarning = "Database is not reachable. Check SQL Server and run the migration.";
            return View(new DashboardViewModel());
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
