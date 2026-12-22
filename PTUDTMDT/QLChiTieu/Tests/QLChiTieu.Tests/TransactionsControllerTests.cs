using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using QLChiTieu.Controllers;
using QLChiTieu.Data;
using QLChiTieu.Models;
using QLChiTieu.Models.ViewModels;
using Xunit;

namespace QLChiTieu.Tests;

public class TransactionsControllerTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly TransactionsController _controller;

    public TransactionsControllerTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();

        _controller = new TransactionsController(_context)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), new InMemoryTempDataProvider())
        };
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }

    [Fact]
    public async Task Index_FiltersByMonthYearAndType_AndCalculatesTotalsCorrectly()
    {
        _context.Transactions.AddRange(
            new Transaction { Title = "Lương T12", Amount = 20_000_000, Type = TransactionOptions.Income, Category = "Lương", TransactionDate = new DateTime(2026, 12, 1) },
            new Transaction { Title = "Ăn trưa T12", Amount = 50_000, Type = TransactionOptions.Expense, Category = "Ăn uống", TransactionDate = new DateTime(2026, 12, 2) },
            new Transaction { Title = "Ăn tối T11", Amount = 120_000, Type = TransactionOptions.Expense, Category = "Ăn uống", TransactionDate = new DateTime(2026, 11, 2) }
        );
        await _context.SaveChangesAsync();

        var result = await _controller.Index(month: 12, year: 2026, type: null, category: null, search: null);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<TransactionIndexViewModel>(viewResult.Model);
        Assert.Equal(2, model.Transactions.Count);
        Assert.Equal(20_000_000L, model.TotalIncome);
        Assert.Equal(50_000L, model.TotalExpense);
        Assert.Equal(19_950_000L, model.Balance);

        // Lọc riêng theo loại Expense trong T12/2026
        var expenseOnly = await _controller.Index(month: 12, year: 2026, type: TransactionOptions.Expense, category: null, search: null);
        var expenseModel = Assert.IsType<TransactionIndexViewModel>(Assert.IsType<ViewResult>(expenseOnly).Model);
        Assert.Single(expenseModel.Transactions);
        Assert.Equal(0L, expenseModel.TotalIncome);
        Assert.Equal(50_000L, expenseModel.TotalExpense);
        Assert.Equal(-50_000L, expenseModel.Balance);
    }

    [Fact]
    public async Task Index_WithInvalidMonthOrType_NormalizesFilters()
    {
        _context.Transactions.Add(
            new Transaction { Title = "Test", Amount = 100_000, Type = TransactionOptions.Income, TransactionDate = new DateTime(2026, 12, 5) }
        );
        await _context.SaveChangesAsync();

        var result = await _controller.Index(month: 13, year: 2026, type: "InvalidType", category: null, search: null);

        var model = Assert.IsType<TransactionIndexViewModel>(Assert.IsType<ViewResult>(result).Model);
        Assert.Null(model.Month);
        Assert.Null(model.Type);
        Assert.Single(model.Transactions);
    }

    [Fact]
    public async Task Create_Edit_Delete_FullCrudFlow_PersistsChangesInSqlite()
    {
        // Create
        var created = new Transaction
        {
            Title = "  Mua sách  ",
            Amount = 250_000,
            Type = TransactionOptions.Expense,
            Category = "Học tập",
            TransactionDate = new DateTime(2026, 12, 10),
            Note = "  Clean Code  "
        };
        var createResult = await _controller.Create(created);
        Assert.IsType<RedirectToActionResult>(createResult);

        var saved = await _context.Transactions.SingleAsync();
        Assert.Equal("Mua sách", saved.Title);
        Assert.Equal(250_000L, saved.Amount);
        Assert.Equal("Clean Code", saved.Note);

        // Edit
        _context.ChangeTracker.Clear();
        var updated = new Transaction
        {
            Id = saved.Id,
            Title = "Mua sách lập trình",
            Amount = 300_000,
            Type = TransactionOptions.Expense,
            Category = "Học tập",
            TransactionDate = new DateTime(2026, 12, 11),
            Note = null
        };
        var editResult = await _controller.Edit(saved.Id, updated);
        Assert.IsType<RedirectToActionResult>(editResult);

        var reloaded = await _context.Transactions.AsNoTracking().SingleAsync(t => t.Id == saved.Id);
        Assert.Equal("Mua sách lập trình", reloaded.Title);
        Assert.Equal(300_000L, reloaded.Amount);

        // Delete
        var deleteResult = await _controller.DeleteConfirmed(saved.Id);
        Assert.IsType<RedirectToActionResult>(deleteResult);
        Assert.Empty(await _context.Transactions.ToListAsync());
    }

    [Fact]
    public async Task Create_WithInvalidTypeOrDefaultDate_ReturnsViewWithModelErrors()
    {
        var invalid = new Transaction
        {
            Title = "Giao dịch lỗi",
            Amount = 50_000,
            Type = "Transfer",
            TransactionDate = default
        };

        var result = await _controller.Create(invalid);

        Assert.IsType<ViewResult>(result);
        Assert.False(_controller.ModelState.IsValid);
        Assert.True(_controller.ModelState.ContainsKey(nameof(Transaction.Type)));
        Assert.True(_controller.ModelState.ContainsKey(nameof(Transaction.TransactionDate)));
        Assert.Empty(await _context.Transactions.ToListAsync());
    }

    [Theory]
    [InlineData("", 50000, "Expense", false)]
    [InlineData("Ăn sáng", 0, "Expense", false)]
    [InlineData("Ăn sáng", -1000, "Expense", false)]
    [InlineData("Ăn sáng", 50000, "Invalid", false)]
    [InlineData("Ăn sáng", 50000, "Expense", true)]
    [InlineData("Lương", 15000000, "Income", true)]
    public void TransactionModel_DataAnnotationsValidation_EnforcesRequiredRules(
        string title,
        long amount,
        string type,
        bool expectedValid)
    {
        var model = new Transaction
        {
            Title = title,
            Amount = amount,
            Type = type,
            TransactionDate = new DateTime(2026, 12, 22)
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.Equal(expectedValid, isValid);
    }

    private sealed class InMemoryTempDataProvider : ITempDataProvider
    {
        private readonly Dictionary<string, object> _data = new();
        public IDictionary<string, object> LoadTempData(HttpContext context) => _data;
        public void SaveTempData(HttpContext context, IDictionary<string, object> values)
        {
            _data.Clear();
            foreach (var kv in values)
            {
                if (kv.Value is not null)
                {
                    _data[kv.Key] = kv.Value;
                }
            }
        }
    }
}
