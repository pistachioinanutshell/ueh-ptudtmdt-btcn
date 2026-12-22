using System.ComponentModel.DataAnnotations;

namespace QLChiTieu.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề giao dịch.")]
    [StringLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự.")]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số tiền.")]
    [Range(1, long.MaxValue, ErrorMessage = "Số tiền phải lớn hơn 0.")]
    [Display(Name = "Số tiền (VNĐ)")]
    [DisplayFormat(DataFormatString = "{0:N0}")]
    public long Amount { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn loại giao dịch.")]
    [RegularExpression("^(Income|Expense)$", ErrorMessage = "Loại giao dịch phải là Income hoặc Expense.")]
    [StringLength(20)]
    [Display(Name = "Loại")]
    public string Type { get; set; } = TransactionOptions.Expense;

    [StringLength(100, ErrorMessage = "Danh mục không được vượt quá 100 ký tự.")]
    [Display(Name = "Danh mục")]
    public string? Category { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày giao dịch.")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày giao dịch")]
    public DateTime TransactionDate { get; set; } = DateTime.Today;

    [StringLength(500, ErrorMessage = "Ghi chú không được vượt quá 500 ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }
}
