namespace QLChiTieu.Models;

public static class TransactionOptions
{
    public const string Income = "Income";
    public const string Expense = "Expense";

    public static readonly string[] Types = [Income, Expense];

    public static string GetDisplayName(string? type) => type switch
    {
        Income => "Thu (Income)",
        Expense => "Chi (Expense)",
        _ => type ?? string.Empty
    };

    public static readonly string[] IncomeCategories =
    [
        "Lương",
        "Thưởng",
        "Phụ cấp",
        "Đầu tư",
        "Bán hàng",
        "Thu nhập khác"
    ];

    public static readonly string[] ExpenseCategories =
    [
        "Ăn uống",
        "Di chuyển",
        "Nhà ở & Hóa đơn",
        "Mua sắm",
        "Học tập",
        "Sức khỏe",
        "Giải trí",
        "Chi tiêu khác"
    ];

    public static readonly string[] AllCategories =
        [.. IncomeCategories, .. ExpenseCategories];
}
