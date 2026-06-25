using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.DTOs;

/// <summary>
/// DTO tạo đánh giá bác sĩ.
/// </summary>
public class CreateReviewDto
{
    /// <summary>
    /// Mã cuộc hẹn.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Cuộc hẹn")]
    public int AppointmentId { get; set; }

    /// <summary>
    /// Mã bệnh nhân.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Mã bệnh nhân")]
    public string PatientId { get; set; } = string.Empty;

    /// <summary>
    /// Mã hồ sơ bác sĩ.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Bác sĩ")]
    public int DoctorProfileId { get; set; }

    /// <summary>
    /// Điểm đánh giá (1 – 5).
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Range(1, 5, ErrorMessage = "{0} phải từ {1} đến {2} sao.")]
    [Display(Name = "Đánh giá")]
    public int Rating { get; set; }

    /// <summary>
    /// Nội dung bình luận.
    /// </summary>
    [MaxLength(1000, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Bình luận")]
    public string? Comment { get; set; }
}
