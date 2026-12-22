namespace QLChiTieu.Models.ViewModels;

public class TransactionIndexViewModel
{
    public int? Month { get; set; }
    public int? Year { get; set; }
    public string? Type { get; set; }
    public string? Category { get; set; }
    public string? Search { get; set; }

    public long TotalIncome { get; set; }
    public long TotalExpense { get; set; }
    public long Balance => TotalIncome - TotalExpense;

    public List<string> AvailableCategories { get; set; } = [];
    public List<Transaction> Transactions { get; set; } = [];
}
