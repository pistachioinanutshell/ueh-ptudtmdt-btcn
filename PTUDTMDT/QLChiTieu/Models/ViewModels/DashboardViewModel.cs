namespace QLChiTieu.Models.ViewModels;

public class CategorySummaryItem
{
    public string Category { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public long TotalAmount { get; set; }
    public int Count { get; set; }
    public double Percentage { get; set; }
}

public class MonthlyChartPoint
{
    public int Month { get; set; }
    public string Label => $"Tháng {Month}";
    public long Income { get; set; }
    public long Expense { get; set; }
}

public class DashboardViewModel
{
    public int SelectedMonth { get; set; }
    public int SelectedYear { get; set; }
    public List<int> AvailableYears { get; set; } = [];

    public long TotalIncome { get; set; }
    public long TotalExpense { get; set; }
    public long Balance => TotalIncome - TotalExpense;
    public int TotalTransactions { get; set; }

    public List<MonthlyChartPoint> MonthlyComparison { get; set; } = [];
    public List<CategorySummaryItem> ExpenseByCategory { get; set; } = [];
    public List<CategorySummaryItem> CategorySummaries { get; set; } = [];
    public List<Transaction> RecentTransactions { get; set; } = [];

    public bool HasMonthlyData => TotalTransactions > 0;
    public bool HasYearlyData => MonthlyComparison.Any(m => m.Income > 0 || m.Expense > 0);
    public bool HasExpenseCategoryData => ExpenseByCategory.Any();
}
