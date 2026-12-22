using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;

namespace QLChiTieu.Controllers;

public class SettingsController : Controller
{
    private readonly AppDbContext _context;

    public SettingsController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["TotalTransactions"] = await _context.Transactions.CountAsync(cancellationToken);
        ViewData["DatabaseProvider"] = _context.Database.ProviderName ?? "SQLite";
        return View();
    }
}
