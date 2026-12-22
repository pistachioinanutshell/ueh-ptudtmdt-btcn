using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Models.ViewModels;

namespace QLChiTieu.Services;

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _context;

    public DashboardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardViewModel> GetDashboardAsync(
        int month,
        int year,
        CancellationToken cancellationToken = default)
    {
        var monthStart = new DateTime(year, month, 1);
        var monthEnd = monthStart.AddMonths(1);
        var yearStart = new DateTime(year, 1, 1);
        var yearEnd = yearStart.AddYears(1);

        var monthQuery = _context.Transactions
            .AsNoTracking()
            .Where(t => t.TransactionDate >= monthStart && t.TransactionDate < monthEnd);

        // 1. Truy vấn tổng hợp KPI trực tiếp từ SQLite cho tháng/năm được chọn
        var totalTransactions = await monthQuery.CountAsync(cancellationToken);
        var totalIncome = await monthQuery
            .Where(t => t.Type == TransactionOptions.Income)
            .SumAsync(t => (long?)t.Amount, cancellationToken) ?? 0L;
        var totalExpense = await monthQuery
            .Where(t => t.Type == TransactionOptions.Expense)
            .SumAsync(t => (long?)t.Amount, cancellationToken) ?? 0L;

        // 2. Truy vấn tổng hợp Thu / Chi theo từng tháng trong năm được chọn (cho biểu đồ cột)
        var yearlyGrouped = await _context.Transactions
            .AsNoTracking()
            .Where(t => t.TransactionDate >= yearStart && t.TransactionDate < yearEnd)
            .GroupBy(t => new { t.TransactionDate.Month, t.Type })
            .Select(g => new
            {
                g.Key.Month,
                g.Key.Type,
                Total = g.Sum(x => x.Amount)
            })
            .ToListAsync(cancellationToken);

        var monthlyComparison = Enumerable.Range(1, 12)
            .Select(m => new MonthlyChartPoint
            {
                Month = m,
                Income = yearlyGrouped
                    .Where(x => x.Month == m && x.Type == TransactionOptions.Income)
                    .Sum(x => x.Total),
                Expense = yearlyGrouped
                    .Where(x => x.Month == m && x.Type == TransactionOptions.Expense)
                    .Sum(x => x.Total)
            })
            .ToList();

        // 3. Truy vấn tổng hợp theo Category trong tháng được chọn (bảng tổng hợp + doughnut chi tiêu)
        var rawCategoryGroups = await monthQuery
            .GroupBy(t => new { t.Category, t.Type })
            .Select(g => new
            {
                g.Key.Category,
                g.Key.Type,
                TotalAmount = g.Sum(x => x.Amount),
                Count = g.Count()
            })
            .ToListAsync(cancellationToken);

        var categorySummaries = rawCategoryGroups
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

        var expenseByCategory = categorySummaries
            .Where(c => c.Type == TransactionOptions.Expense && c.TotalAmount > 0)
            .Select(c => new CategorySummaryItem
            {
                Category = c.Category,
                Type = c.Type,
                TotalAmount = c.TotalAmount,
                Count = c.Count,
                Percentage = totalExpense > 0
                    ? Math.Round((double)c.TotalAmount * 100.0 / totalExpense, 1)
                    : 0
            })
            .OrderByDescending(c => c.TotalAmount)
            .ToList();

        // 4. Danh sách giao dịch gần đây trong tháng được chọn
        var recentTransactions = await monthQuery
            .OrderByDescending(t => t.TransactionDate)
            .ThenByDescending(t => t.Id)
            .Take(8)
            .ToListAsync(cancellationToken);

        // 5. Danh sách năm động dựa trên dữ liệu thực tế + năm hiện tại + năm đang chọn
        var dbYears = await _context.Transactions
            .AsNoTracking()
            .Select(t => t.TransactionDate.Year)
            .Distinct()
            .ToListAsync(cancellationToken);

        var availableYears = dbYears
            .Append(DateTime.Today.Year)
            .Append(year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToList();

        return new DashboardViewModel
        {
            SelectedMonth = month,
            SelectedYear = year,
            AvailableYears = availableYears,
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            TotalTransactions = totalTransactions,
            MonthlyComparison = monthlyComparison,
            ExpenseByCategory = expenseByCategory,
            CategorySummaries = categorySummaries,
            RecentTransactions = recentTransactions
        };
    }
}
