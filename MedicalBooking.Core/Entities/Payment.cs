using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MedicalBooking.Core.Enums;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Thông tin thanh toán cho lịch hẹn.
/// Quan hệ 1-1 với Appointment.
/// </summary>
public class Payment
{
    /// <summary>
    /// Khóa chính.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Khóa ngoại tới lịch hẹn (unique - quan hệ 1-1).
    /// </summary>
    [Required]
    public int AppointmentId { get; set; }

    /// <summary>
    /// Số tiền thanh toán (VNĐ).
    /// </summary>
    [Required(ErrorMessage = "Số tiền thanh toán là bắt buộc.")]
    [Range(0, double.MaxValue, ErrorMessage = "Số tiền phải lớn hơn hoặc bằng 0.")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Số tiền")]
    public decimal Amount { get; set; }

    /// <summary>
    /// Phương thức thanh toán.
    /// </summary>
    [Required(ErrorMessage = "Phương thức thanh toán là bắt buộc.")]
    [Display(Name = "Phương thức thanh toán")]
    public PaymentMethod Method { get; set; }

    /// <summary>
    /// Trạng thái thanh toán.
    /// </summary>
    [Required]
    [Display(Name = "Trạng thái")]
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    /// <summary>
    /// Mã giao dịch từ cổng thanh toán (VNPay, MoMo, v.v.).
    /// </summary>
    [MaxLength(200, ErrorMessage = "Mã giao dịch không được vượt quá 200 ký tự.")]
    [Display(Name = "Mã giao dịch")]
    public string? TransactionId { get; set; }

    /// <summary>
    /// Thời điểm thanh toán thành công (UTC).
    /// </summary>
    [Display(Name = "Ngày thanh toán")]
    public DateTime? PaidAt { get; set; }

    /// <summary>
    /// Số hóa đơn.
    /// </summary>
    [MaxLength(50, ErrorMessage = "Số hóa đơn không được vượt quá 50 ký tự.")]
    [Display(Name = "Số hóa đơn")]
    public string? InvoiceNumber { get; set; }

    /// <summary>
    /// Đường dẫn file hóa đơn (PDF).
    /// </summary>
    [MaxLength(500)]
    [Display(Name = "Hóa đơn")]
    public string? InvoiceUrl { get; set; }

    /// <summary>
    /// Thời điểm tạo bản ghi thanh toán (UTC).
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
