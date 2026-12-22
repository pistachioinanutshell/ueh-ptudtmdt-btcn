using Microsoft.AspNetCore.Mvc;
using QLChiTieu.Services;

namespace QLChiTieu.Controllers;

public class ReportsController : Controller
{
    private readonly IDashboardService _dashboardService;

    public ReportsController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    public async Task<IActionResult> Index(int? month, int? year, CancellationToken cancellationToken)
    {
        var selectedMonth = month is >= 1 and <= 12 ? month.Value : DateTime.Today.Month;
        var selectedYear = year is >= 2000 and <= 2100 ? year.Value : DateTime.Today.Year;

        var model = await _dashboardService.GetDashboardAsync(selectedMonth, selectedYear, cancellationToken);
        return View(model);
    }
}
