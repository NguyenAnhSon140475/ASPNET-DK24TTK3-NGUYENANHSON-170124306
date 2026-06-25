using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Hồ sơ bệnh án được tạo sau khi khám bệnh.
/// Mỗi lịch hẹn có thể có nhiều bản ghi bệnh án.
/// </summary>
public class MedicalRecord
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
    /// Chẩn đoán bệnh.
    /// </summary>
    [Required(ErrorMessage = "Chẩn đoán là bắt buộc.")]
    [MaxLength(2000, ErrorMessage = "Chẩn đoán không được vượt quá 2000 ký tự.")]
    [Display(Name = "Chẩn đoán")]
    public string Diagnosis { get; set; } = string.Empty;

    /// <summary>
    /// Kết quả thăm khám lâm sàng.
    /// </summary>
    [MaxLength(2000, ErrorMessage = "Kết quả thăm khám không được vượt quá 2000 ký tự.")]
    [Display(Name = "Kết quả thăm khám")]
    public string? Examination { get; set; }

    /// <summary>
    /// Kết quả xét nghiệm (nếu có).
    /// </summary>
    [MaxLength(2000, ErrorMessage = "Kết quả xét nghiệm không được vượt quá 2000 ký tự.")]
    [Display(Name = "Kết quả xét nghiệm")]
    public string? LabResults { get; set; }

    /// <summary>
    /// Khuyến nghị / lời dặn của bác sĩ.
    /// </summary>
    [MaxLength(2000, ErrorMessage = "Khuyến nghị không được vượt quá 2000 ký tự.")]
    [Display(Name = "Khuyến nghị")]
    public string? Recommendations { get; set; }

    /// <summary>
    /// Đánh dấu hồ sơ bảo mật (chỉ bác sĩ và bệnh nhân xem được).
    /// </summary>
    [Display(Name = "Bảo mật")]
    public bool IsConfidential { get; set; } = false;

    /// <summary>
    /// Thời điểm tạo hồ sơ (UTC).
    /// </summary>
    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ──────────── Navigation Properties ────────────

    /// <summary>
    /// Lịch hẹn liên kết.
    /// </summary>
    [ForeignKey(nameof(AppointmentId))]
    public Appointment Appointment { get; set; } = null!;
}
