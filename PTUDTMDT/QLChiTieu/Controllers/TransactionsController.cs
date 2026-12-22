using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Controllers;

public class TransactionsController : Controller
{
    private readonly AppDbContext _context;

    public TransactionsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Transactions
    public async Task<IActionResult> Index(int? month, int? year, string? type, string? category, string? search)
    {
        month = month is >= 1 and <= 12 ? month : null;
        year = year is >= 2000 and <= 2100 ? year : null;
        type = !string.IsNullOrWhiteSpace(type) && TransactionOptions.Types.Contains(type) ? type : null;

        var query = _context.Transactions.AsNoTracking().AsQueryable();

        if (year.HasValue)
        {
            query = query.Where(t => t.TransactionDate.Year == year.Value);
        }

        if (month.HasValue)
        {
            query = query.Where(t => t.TransactionDate.Month == month.Value);
        }

        if (type is not null)
        {
            query = query.Where(t => t.Type == type);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var trimmedCategory = category.Trim();
            query = query.Where(t => t.Category == trimmedCategory);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(t =>
                t.Title.ToLower().Contains(keyword) ||
                (t.Category != null && t.Category.ToLower().Contains(keyword)) ||
                (t.Note != null && t.Note.ToLower().Contains(keyword)));
        }

        var transactions = await query
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

        var dbCategories = await _context.Transactions
            .AsNoTracking()
            .Where(t => t.Category != null && t.Category != "")
            .Select(t => t.Category!)
            .Distinct()
            .ToListAsync();

        var availableCategories = TransactionOptions.AllCategories
            .Union(dbCategories)
            .OrderBy(c => c)
            .ToList();

        var viewModel = new TransactionIndexViewModel
        {
            Month = month,
            Year = year,
            Type = type,
            Category = category,
            Search = search,
            TotalIncome = transactions.Where(t => t.Type == TransactionOptions.Income).Sum(t => t.Amount),
            TotalExpense = transactions.Where(t => t.Type == TransactionOptions.Expense).Sum(t => t.Amount),
            AvailableCategories = availableCategories,
            Transactions = transactions
        };

        return View(viewModel);
    }

    // GET: Transactions/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var transaction = await _context.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (transaction is null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    // GET: Transactions/Create
    public IActionResult Create()
    {
        var model = new Transaction
        {
            TransactionDate = DateTime.Today,
            Type = TransactionOptions.Expense
        };
        return View(model);
    }

    // POST: Transactions/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Title,Amount,Type,Category,TransactionDate,Note")] Transaction transaction)
    {
        ValidateTransactionType(transaction);

        if (!ModelState.IsValid)
        {
            return View(transaction);
        }

        transaction.Title = transaction.Title.Trim();
        transaction.Category = string.IsNullOrWhiteSpace(transaction.Category) ? null : transaction.Category.Trim();
        transaction.Note = string.IsNullOrWhiteSpace(transaction.Note) ? null : transaction.Note.Trim();

        _context.Add(transaction);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Đã thêm giao dịch mới thành công.";
        return RedirectToAction(nameof(Index));
    }

    // GET: Transactions/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction is null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    // POST: Transactions/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,Title,Amount,Type,Category,TransactionDate,Note")] Transaction transaction)
    {
        if (id != transaction.Id)
        {
            return NotFound();
        }

        ValidateTransactionType(transaction);

        if (!ModelState.IsValid)
        {
            return View(transaction);
        }

        transaction.Title = transaction.Title.Trim();
        transaction.Category = string.IsNullOrWhiteSpace(transaction.Category) ? null : transaction.Category.Trim();
        transaction.Note = string.IsNullOrWhiteSpace(transaction.Note) ? null : transaction.Note.Trim();

        try
        {
            _context.Update(transaction);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã cập nhật giao dịch thành công.";
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Transactions.AnyAsync(t => t.Id == transaction.Id))
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Transactions/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var transaction = await _context.Transactions
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        if (transaction is null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    // POST: Transactions/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var transaction = await _context.Transactions.FindAsync(id);
        if (transaction is not null)
        {
            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Đã xóa giao dịch thành công.";
        }

        return RedirectToAction(nameof(Index));
    }

    private void ValidateTransactionType(Transaction transaction)
    {
        if (!TransactionOptions.Types.Contains(transaction.Type))
        {
            ModelState.AddModelError(nameof(Transaction.Type), "Loại giao dịch phải là 'Income' hoặc 'Expense'.");
        }

        if (transaction.TransactionDate == default)
        {
            ModelState.AddModelError(nameof(Transaction.TransactionDate), "Vui lòng chọn ngày giao dịch.");
        }
    }
}
