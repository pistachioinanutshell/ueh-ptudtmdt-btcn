using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using QLChiTieu.Models;
using QLChiTieu.Services;

namespace QLChiTieu.Controllers;

public class HomeController : Controller
{
    private readonly IDashboardService _dashboardService;

    public HomeController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(int? month, int? year, CancellationToken cancellationToken)
    {
        var selectedMonth = month is >= 1 and <= 12 ? month.Value : DateTime.Today.Month;
        var selectedYear = year is >= 2000 and <= 2100 ? year.Value : DateTime.Today.Year;

        var viewModel = await _dashboardService.GetDashboardAsync(selectedMonth, selectedYear, cancellationToken);
        return View(viewModel);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
