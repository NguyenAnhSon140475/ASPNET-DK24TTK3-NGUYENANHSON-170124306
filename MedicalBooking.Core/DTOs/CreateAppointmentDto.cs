using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.DTOs;

/// <summary>
/// DTO tạo cuộc hẹn khám bệnh mới.
/// </summary>
public class CreateAppointmentDto
{
    /// <summary>
    /// Mã người dùng (bệnh nhân).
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
    /// Mã khung giờ.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Khung giờ")]
    public int TimeSlotId { get; set; }

    /// <summary>
    /// Mã phòng khám.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Phòng khám")]
    public int ClinicId { get; set; }

    /// <summary>
    /// Triệu chứng mô tả.
    /// </summary>
    [MaxLength(1000, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Triệu chứng")]
    public string? Symptoms { get; set; }

    /// <summary>
    /// Số thẻ bảo hiểm y tế.
    /// </summary>
    [MaxLength(50, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Số bảo hiểm y tế")]
    public string? InsuranceNumber { get; set; }

    /// <summary>
    /// Tỷ lệ bảo hiểm chi trả (0 – 100).
    /// </summary>
    [Range(0, 100, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Tỷ lệ bảo hiểm")]
    public decimal InsuranceCoverage { get; set; }

    /// <summary>
    /// Mã giảm giá (nếu có).
    /// </summary>
    [MaxLength(50, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Mã giảm giá")]
    public string? DiscountCode { get; set; }
}
