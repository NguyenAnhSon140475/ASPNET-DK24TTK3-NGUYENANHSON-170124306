using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Đơn thuốc được kê cho bệnh nhân sau khi khám.
/// Mỗi lịch hẹn có thể có nhiều đơn thuốc.
/// </summary>
public class Prescription
{
    /// <summary>
    /// Khóa chính.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Khóa ngoại tới lịch hẹn.
    /// </summary>
    [Required]
    public int AppointmentId { get; set; }

    /// <summary>
    /// Danh sách thuốc được kê dưới dạng JSON.
    /// Ví dụ: [{"name":"Paracetamol","dosage":"500mg","frequency":"3 lần/ngày","duration":"5 ngày"}]
    /// </summary>
    [Required(ErrorMessage = "Danh sách thuốc là bắt buộc.")]
    [Display(Name = "Danh sách thuốc")]
    public string Medications { get; set; } = "[]";

    /// <summary>
    /// Cảnh báo / lưu ý khi sử dụng thuốc.
    /// </summary>
    [MaxLength(1000, ErrorMessage = "Cảnh báo không được vượt quá 1000 ký tự.")]
    [Display(Name = "Cảnh báo")]
    public string? Warnings { get; set; }

    /// <summary>
    /// Ngày kê đơn (UTC).
    /// </summary>
    [Required(ErrorMessage = "Ngày kê đơn là bắt buộc.")]
    [DataType(DataType.DateTime)]
    [Display(Name = "Ngày kê đơn")]
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Ngày hết hạn tái kê đơn (nếu cho phép mua lại thuốc).
    /// </summary>
    [DataType(DataType.Date)]
    [Display(Name = "Tái kê đơn đến ngày")]
    public DateTime? RefillUntil { get; set; }

    // ──────────── Navigation Properties ────────────

    /// <summary>
    /// Lịch hẹn liên kết.
    /// </summary>
    [ForeignKey(nameof(AppointmentId))]
    public Appointment Appointment { get; set; } = null!;
}
