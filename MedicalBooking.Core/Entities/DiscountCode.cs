using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Mã giảm giá áp dụng cho lịch hẹn khám bệnh.
/// Hỗ trợ giảm theo phần trăm hoặc theo số tiền cố định.
/// </summary>
public class DiscountCode
{
    /// <summary>
    /// Khóa chính.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Mã giảm giá (duy nhất, ví dụ: GIAM20, KHAMFREE).
    /// </summary>
    [Required(ErrorMessage = "Mã giảm giá là bắt buộc.")]
    [MaxLength(50, ErrorMessage = "Mã giảm giá không được vượt quá 50 ký tự.")]
    [Display(Name = "Mã giảm giá")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Giảm giá theo phần trăm (0-100). Giá trị 0 nghĩa là không giảm theo %.
    /// </summary>
    [Range(0, 100, ErrorMessage = "Phần trăm giảm giá phải từ 0 đến 100.")]
    [Column(TypeName = "decimal(5,2)")]
    [Display(Name = "Giảm giá (%)")]
    public decimal DiscountPercent { get; set; }

    /// <summary>
    /// Giảm giá theo số tiền cố định (VNĐ). Giá trị 0 nghĩa là không giảm cố định.
    /// </summary>
    [Range(0, double.MaxValue, ErrorMessage = "Số tiền giảm phải lớn hơn hoặc bằng 0.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Giảm giá (VNĐ)")]
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Số lần sử dụng tối đa.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Số lần sử dụng tối đa phải lớn hơn 0.")]
    [Display(Name = "Số lần sử dụng tối đa")]
    public int MaxUses { get; set; }

    /// <summary>
    /// Số lần đã sử dụng.
    /// </summary>
    [Range(0, int.MaxValue)]
    [Display(Name = "Đã sử dụng")]
    public int CurrentUses { get; set; } = 0;

    /// <summary>
    /// Ngày bắt đầu hiệu lực.
    /// </summary>
    [Required(ErrorMessage = "Ngày bắt đầu là bắt buộc.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Hiệu lực từ")]
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// Ngày hết hiệu lực.
    /// </summary>
    [Required(ErrorMessage = "Ngày kết thúc là bắt buộc.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Hiệu lực đến")]
    public DateTime ValidTo { get; set; }

    /// <summary>
    /// Mã giảm giá đang hoạt động hay không.
    /// </summary>
    [Display(Name = "Đang hoạt động")]
    public bool IsActive { get; set; } = true;

    // ──────────── Navigation Properties ────────────

    /// <summary>
    /// Danh sách lịch hẹn đã sử dụng mã giảm giá này.
    /// </summary>
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
