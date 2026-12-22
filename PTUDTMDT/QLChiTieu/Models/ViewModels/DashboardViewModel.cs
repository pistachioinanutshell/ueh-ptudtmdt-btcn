namespace QLChiTieu.Models.ViewModels;

public class CategorySummaryItem
{
    public string Category { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public long TotalAmount { get; set; }
    public int Count { get; set; }
}

public class DashboardViewModel
{
    public int SelectedMonth { get; set; }
    public int SelectedYear { get; set; }
    public long TotalIncome { get; set; }
    public long TotalExpense { get; set; }
    public long Balance => TotalIncome - TotalExpense;
    public int TotalTransactions { get; set; }
    public List<Transaction> RecentTransactions { get; set; } = [];
    public List<CategorySummaryItem> CategorySummaries { get; set; } = [];
}
