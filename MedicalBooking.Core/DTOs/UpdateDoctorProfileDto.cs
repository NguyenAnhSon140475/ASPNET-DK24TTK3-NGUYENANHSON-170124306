using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.DTOs;

/// <summary>
/// DTO cập nhật hồ sơ bác sĩ. Các trường nullable cho phép cập nhật từng phần.
/// </summary>
public class UpdateDoctorProfileDto
{
    /// <summary>
    /// Tiểu sử / giới thiệu.
    /// </summary>
    [MaxLength(2000, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Tiểu sử")]
    public string? Bio { get; set; }

    /// <summary>
    /// Trình độ học vấn.
    /// </summary>
    [MaxLength(500, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Học vấn")]
    public string? Education { get; set; }

    /// <summary>
    /// Chuyên khoa.
    /// </summary>
    [MaxLength(200, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Chuyên khoa")]
    public string? Specialization { get; set; }

    /// <summary>
    /// Phí tư vấn / khám bệnh.
    /// </summary>
    [Range(0, 50_000_000, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Phí khám")]
    public decimal? ConsultationFee { get; set; }

    /// <summary>
    /// Phí tư vấn tính theo phút.
    /// </summary>
    [Range(0, 10_000_000, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Phí khám theo phút")]
    public decimal? ConsultationFeePerMinute { get; set; }

    /// <summary>
    /// Số năm kinh nghiệm.
    /// </summary>
    [Range(0, 80, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Số năm kinh nghiệm")]
    public int? YearsOfExperience { get; set; }

    /// <summary>
    /// Đường dẫn chứng chỉ / bằng cấp.
    /// </summary>
    [MaxLength(500, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Url(ErrorMessage = "{0} không phải đường dẫn hợp lệ.")]
    [Display(Name = "Chứng chỉ")]
    public string? CertificationUrl { get; set; }
}
