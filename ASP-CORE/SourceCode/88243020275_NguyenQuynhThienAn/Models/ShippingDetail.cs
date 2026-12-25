using System.ComponentModel.DataAnnotations;

namespace _88243020275_NguyenQuynhThienAn.Models;

public class ShippingDetail
{
    public int ID { get; set; }

    [Display(Name = "Tên")]
    [Required(ErrorMessage = "Vui lòng nhập tên")]
    public string Name { get; set; }

    [Display(Name = "Địa chỉ")]
    [Required(ErrorMessage = "Vui lòng nhập địa chỉ")]
    public string Address { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; }

    [Display(Name = "Mobile")]
    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    public string Mobile { get; set; }

    [Display(Name = "Ngày giao")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime ReleaseDate { get; set; }

}
