using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Services;
using Xunit;

namespace QLChiTieu.Tests;

public class DashboardServiceTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly DashboardService _service;

    public DashboardServiceTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
        _service = new DashboardService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task GetDashboardAsync_WhenDatabaseIsEmpty_ReturnsZeroTotalsAndEmptyFlags()
    {
        var result = await _service.GetDashboardAsync(month: 12, year: 2026);

        Assert.Equal(12, result.SelectedMonth);
        Assert.Equal(2026, result.SelectedYear);
        Assert.Equal(0L, result.TotalIncome);
        Assert.Equal(0L, result.TotalExpense);
        Assert.Equal(0L, result.Balance);
        Assert.Equal(0, result.TotalTransactions);
        Assert.False(result.HasMonthlyData);
        Assert.False(result.HasYearlyData);
        Assert.False(result.HasExpenseCategoryData);
        Assert.Equal(12, result.MonthlyComparison.Count);
        Assert.All(result.MonthlyComparison, m =>
        {
            Assert.Equal(0L, m.Income);
            Assert.Equal(0L, m.Expense);
        });
    }

    [Fact]
    public async Task GetDashboardAsync_CalculatesTotalIncomeExpenseBalanceAndCount_ForSelectedMonthOnly()
    {
        _context.Transactions.AddRange(
            new Transaction { Title = "Lương T12", Amount = 15_000_000, Type = TransactionOptions.Income, Category = "Lương", TransactionDate = new DateTime(2026, 12, 1) },
            new Transaction { Title = "Thưởng T12", Amount = 2_500_000, Type = TransactionOptions.Income, Category = "Thưởng", TransactionDate = new DateTime(2026, 12, 10) },
            new Transaction { Title = "Ăn uống T12", Amount = 3_000_000, Type = TransactionOptions.Expense, Category = "Ăn uống", TransactionDate = new DateTime(2026, 12, 12) },
            new Transaction { Title = "Hóa đơn T12", Amount = 1_500_000, Type = TransactionOptions.Expense, Category = "Nhà ở & Hóa đơn", TransactionDate = new DateTime(2026, 12, 20) },
            // Khác tháng (T11/2026) và khác năm (T12/2025) không được cộng vào KPI T12/2026
            new Transaction { Title = "Lương T11", Amount = 10_000_000, Type = TransactionOptions.Income, Category = "Lương", TransactionDate = new DateTime(2026, 11, 5) },
            new Transaction { Title = "Chi T12/2025", Amount = 9_000_000, Type = TransactionOptions.Expense, Category = "Mua sắm", TransactionDate = new DateTime(2025, 12, 15) }
        );
        await _context.SaveChangesAsync();

        var result = await _service.GetDashboardAsync(month: 12, year: 2026);

        Assert.Equal(17_500_000L, result.TotalIncome);
        Assert.Equal(4_500_000L, result.TotalExpense);
        Assert.Equal(13_000_000L, result.Balance);
        Assert.Equal(4, result.TotalTransactions);
        Assert.True(result.HasMonthlyData);
        Assert.True(result.HasYearlyData);
    }

    [Fact]
    public async Task GetDashboardAsync_WhenExpenseExceedsIncome_ReturnsNegativeBalance()
    {
        _context.Transactions.AddRange(
            new Transaction { Title = "Phụ cấp", Amount = 1_000_000, Type = TransactionOptions.Income, Category = "Phụ cấp", TransactionDate = new DateTime(2026, 5, 2) },
            new Transaction { Title = "Mua laptop", Amount = 18_500_000, Type = TransactionOptions.Expense, Category = "Mua sắm", TransactionDate = new DateTime(2026, 5, 8) }
        );
        await _context.SaveChangesAsync();

        var result = await _service.GetDashboardAsync(month: 5, year: 2026);

        Assert.Equal(1_000_000L, result.TotalIncome);
        Assert.Equal(18_500_000L, result.TotalExpense);
        Assert.Equal(-17_500_000L, result.Balance);
    }

    [Fact]
    public async Task GetDashboardAsync_SupportsLargeLongAmounts_WithoutOverflow()
    {
        _context.Transactions.AddRange(
            new Transaction { Title = "Thu lớn 1", Amount = 3_000_000_000L, Type = TransactionOptions.Income, Category = "Đầu tư", TransactionDate = new DateTime(2026, 8, 1) },
            new Transaction { Title = "Chi lớn 1", Amount = 1_200_000_000L, Type = TransactionOptions.Expense, Category = "Đầu tư", TransactionDate = new DateTime(2026, 8, 2) }
        );
        await _context.SaveChangesAsync();

        var result = await _service.GetDashboardAsync(month: 8, year: 2026);

        Assert.Equal(3_000_000_000L, result.TotalIncome);
        Assert.Equal(1_200_000_000L, result.TotalExpense);
        Assert.Equal(1_800_000_000L, result.Balance);
    }

    [Fact]
    public async Task GetDashboardAsync_Builds12MonthBarChartAndExpenseDoughnut_Accurately()
    {
        _context.Transactions.AddRange(
            new Transaction { Title = "Lương T1", Amount = 12_000_000, Type = TransactionOptions.Income, Category = "Lương", TransactionDate = new DateTime(2026, 1, 5) },
            new Transaction { Title = "Ăn uống T1", Amount = 2_000_000, Type = TransactionOptions.Expense, Category = "Ăn uống", TransactionDate = new DateTime(2026, 1, 10) },
            new Transaction { Title = "Ăn uống T1 #2", Amount = 1_000_000, Type = TransactionOptions.Expense, Category = "Ăn uống", TransactionDate = new DateTime(2026, 1, 15) },
            new Transaction { Title = "Chi không danh mục", Amount = 1_000_000, Type = TransactionOptions.Expense, Category = null, TransactionDate = new DateTime(2026, 1, 20) },
            new Transaction { Title = "Chi T6", Amount = 500_000, Type = TransactionOptions.Expense, Category = "Di chuyển", TransactionDate = new DateTime(2026, 6, 3) }
        );
        await _context.SaveChangesAsync();

        var result = await _service.GetDashboardAsync(month: 1, year: 2026);

        // Kiểm tra biểu đồ cột 12 tháng
        Assert.Equal(12, result.MonthlyComparison.Count);
        Assert.Equal(12_000_000L, result.MonthlyComparison[0].Income);
        Assert.Equal(4_000_000L, result.MonthlyComparison[0].Expense);
        Assert.Equal(0L, result.MonthlyComparison[5].Income);
        Assert.Equal(500_000L, result.MonthlyComparison[5].Expense);

        // Kiểm tra biểu đồ Doughnut cơ cấu chi tiêu T1 (chỉ tính Expense)
        Assert.True(result.HasExpenseCategoryData);
        Assert.Equal(2, result.ExpenseByCategory.Count);
        Assert.Equal("Ăn uống", result.ExpenseByCategory[0].Category);
        Assert.Equal(3_000_000L, result.ExpenseByCategory[0].TotalAmount);
        Assert.Equal(75.0, result.ExpenseByCategory[0].Percentage);
        Assert.Equal("Chưa phân loại", result.ExpenseByCategory[1].Category);
        Assert.Equal(1_000_000L, result.ExpenseByCategory[1].TotalAmount);
        Assert.Equal(25.0, result.ExpenseByCategory[1].Percentage);
    }
}
