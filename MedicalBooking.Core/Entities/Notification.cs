using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MedicalBooking.Core.Enums;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Thông báo gửi đến người dùng (nhắc lịch hẹn, xác nhận, hệ thống, v.v.).
/// </summary>
public class Notification
{
    /// <summary>
    /// Khóa chính.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Khóa ngoại tới người nhận (ApplicationUser).
    /// </summary>
    [Required]
    [MaxLength(450)]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Tiêu đề thông báo.
    /// </summary>
    [Required(ErrorMessage = "Tiêu đề thông báo là bắt buộc.")]
    [MaxLength(200, ErrorMessage = "Tiêu đề không được vượt quá 200 ký tự.")]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Nội dung thông báo.
    /// </summary>
    [Required(ErrorMessage = "Nội dung thông báo là bắt buộc.")]
    [MaxLength(1000, ErrorMessage = "Nội dung không được vượt quá 1000 ký tự.")]
    [Display(Name = "Nội dung")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Đường dẫn hành động khi nhấn vào thông báo (ví dụ: /Appointment/Details/5).
    /// </summary>
    [MaxLength(500)]
    [Display(Name = "Đường dẫn")]
    public string? ActionUrl { get; set; }

    /// <summary>
    /// Loại thông báo (nhắc lịch, xác nhận, hệ thống, v.v.).
    /// </summary>
    [Required]
    [Display(Name = "Loại thông báo")]
    public NotificationType Type { get; set; }

    /// <summary>
    /// Người dùng đã đọc thông báo chưa.
    /// </summary>
    [Display(Name = "Đã đọc")]
    public bool IsRead { get; set; } = false;

    /// <summary>
    /// Thời điểm tạo thông báo (UTC).
    /// </summary>
    [Display(Name = "Ngày tạo")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // ──────────── Navigation Properties ────────────

    /// <summary>
    /// Người nhận thông báo.
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;
}
