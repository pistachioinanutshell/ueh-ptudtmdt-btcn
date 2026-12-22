using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(int? month, int? year)
    {
        var selectedMonth = month is >= 1 and <= 12 ? month.Value : DateTime.Today.Month;
        var selectedYear = year is >= 2000 and <= 2100 ? year.Value : DateTime.Today.Year;

        var monthlyTransactions = await _context.Transactions
            .AsNoTracking()
            .Where(t => t.TransactionDate.Month == selectedMonth && t.TransactionDate.Year == selectedYear)
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        var categorySummaries = monthlyTransactions
            .GroupBy(t => new
            {
                Category = string.IsNullOrWhiteSpace(t.Category) ? "Chưa phân loại" : t.Category,
                t.Type
            })
            .Select(g => new CategorySummaryItem
            {
                Category = g.Key.Category,
                Type = g.Key.Type,
                TotalAmount = g.Sum(x => x.Amount),
                Count = g.Count()
            })
            .OrderByDescending(x => x.TotalAmount)
            .ToList();

        var viewModel = new DashboardViewModel
        {
            SelectedMonth = selectedMonth,
            SelectedYear = selectedYear,
            TotalIncome = monthlyTransactions.Where(t => t.Type == TransactionOptions.Income).Sum(t => t.Amount),
            TotalExpense = monthlyTransactions.Where(t => t.Type == TransactionOptions.Expense).Sum(t => t.Amount),
            TotalTransactions = monthlyTransactions.Count,
            RecentTransactions = monthlyTransactions.Take(8).ToList(),
            CategorySummaries = categorySummaries
        };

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
