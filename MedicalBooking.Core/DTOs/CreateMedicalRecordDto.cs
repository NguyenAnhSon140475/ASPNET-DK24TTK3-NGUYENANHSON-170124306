using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.DTOs;

/// <summary>
/// DTO tạo hồ sơ bệnh án mới.
/// </summary>
public class CreateMedicalRecordDto
{
    /// <summary>
    /// Mã cuộc hẹn.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Cuộc hẹn")]
    public int AppointmentId { get; set; }

    /// <summary>
    /// Chẩn đoán.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [MaxLength(2000, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Chẩn đoán")]
    public string Diagnosis { get; set; } = string.Empty;

    /// <summary>
    /// Kết quả khám lâm sàng.
    /// </summary>
    [MaxLength(2000, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Khám lâm sàng")]
    public string? Examination { get; set; }

    /// <summary>
    /// Kết quả xét nghiệm.
    /// </summary>
    [MaxLength(2000, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Kết quả xét nghiệm")]
    public string? LabResults { get; set; }

    /// <summary>
    /// Khuyến nghị / hướng dẫn.
    /// </summary>
    [MaxLength(2000, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Khuyến nghị")]
    public string? Recommendations { get; set; }

    /// <summary>
    /// Hồ sơ có bảo mật đặc biệt hay không.
    /// </summary>
    [Display(Name = "Bảo mật")]
    public bool IsConfidential { get; set; }
}
