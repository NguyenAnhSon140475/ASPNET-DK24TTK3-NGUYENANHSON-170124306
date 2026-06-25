using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MedicalBooking.Core.Enums;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Đánh giá của bệnh nhân về bác sĩ sau khi khám.
/// Cần được quản trị viên duyệt trước khi hiển thị công khai.
/// </summary>
public class Review
{
    /// <summary>
    /// Khóa chính.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Khóa ngoại tới lịch hẹn đã hoàn thành.
    /// </summary>
    [Required]
    public int AppointmentId { get; set; }

    /// <summary>
    /// Khóa ngoại tới bệnh nhân viết đánh giá (ApplicationUser).
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string PatientId { get; set; } = string.Empty;

    /// <summary>
    /// Khóa ngoại tới hồ sơ bác sĩ được đánh giá.
    /// </summary>
    [Required]
    public int DoctorProfileId { get; set; }

    /// <summary>
    /// Điểm đánh giá (1-5 sao).
    /// </summary>
    [Required(ErrorMessage = "Điểm đánh giá là bắt buộc.")]
    [Range(1, 5, ErrorMessage = "Điểm đánh giá phải từ 1 đến 5 sao.")]
    [Display(Name = "Điểm đánh giá")]
    public int Rating { get; set; }

    /// <summary>
    /// Nhận xét bằng văn bản.
    /// </summary>
    [MaxLength(2000, ErrorMessage = "Nhận xét không được vượt quá 2000 ký tự.")]
    [Display(Name = "Nhận xét")]
    public string? Comment { get; set; }

    /// <summary>
    /// Trạng thái duyệt đánh giá.
    /// </summary>
    [Required]
    [Display(Name = "Trạng thái")]
    public ReviewStatus Status { get; set; } = ReviewStatus.Pending;

    /// <summary>
    /// Thời điểm tạo đánh giá (UTC).
    /// </summary>
    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ──────────── Navigation Properties ────────────

    /// <summary>
    /// Lịch hẹn liên kết.
    /// </summary>
    [ForeignKey(nameof(AppointmentId))]
    public Appointment Appointment { get; set; } = null!;

    /// <summary>
    /// Bệnh nhân viết đánh giá.
    /// </summary>
    [ForeignKey(nameof(PatientId))]
    public ApplicationUser Patient { get; set; } = null!;

    /// <summary>
    /// Bác sĩ được đánh giá.
    /// </summary>
    [ForeignKey(nameof(DoctorProfileId))]
    public DoctorProfile Doctor { get; set; } = null!;
}
