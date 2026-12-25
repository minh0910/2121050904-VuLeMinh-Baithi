using System.ComponentModel.DataAnnotations;

namespace ThiCongNgheThongTin.Models;

public class ExamResult
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên")]
    [StringLength(20)]
    [RegularExpression(@"^\d+$", ErrorMessage = "Mã sinh viên chỉ được nhập số")]
    [Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    [StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập môn thi")]
    [StringLength(100)]
    [Display(Name = "Môn thi")]
    public string Subject { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "10", ErrorMessage = "Điểm phải từ 0 đến 10")]
    [Display(Name = "Điểm")]
    public decimal Score { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày thi")]
    [DataType(DataType.Date)]
    [Display(Name = "Ngày thi")]
    public DateTime ExamDate { get; set; } = DateTime.Today;

    [StringLength(250)]
    [Display(Name = "Ghi chú")]
    public string? Note { get; set; }
}
