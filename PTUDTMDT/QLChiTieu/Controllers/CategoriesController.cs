using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Controllers;

public class CategoriesController : Controller
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var grouped = await _context.Transactions
            .AsNoTracking()
            .GroupBy(t => new { t.Category, t.Type })
            .Select(g => new
            {
                g.Key.Category,
                g.Key.Type,
                TotalAmount = g.Sum(x => x.Amount),
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        var items = grouped
            .GroupBy(x => new
            {
                Category = string.IsNullOrWhiteSpace(x.Category) ? "Chưa phân loại" : x.Category.Trim(),
                x.Type
            })
            .Select(g => new CategorySummaryItem
            {
                Category = g.Key.Category,
                Type = g.Key.Type,
                TotalAmount = g.Sum(x => x.TotalAmount),
                Count = g.Sum(x => x.Count)
            })
            .OrderByDescending(x => x.TotalAmount)
            .ToList();

        return View(items);
    }
}
