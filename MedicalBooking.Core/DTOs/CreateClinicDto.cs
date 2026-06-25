using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.DTOs;

/// <summary>
/// DTO tạo phòng khám mới.
/// </summary>
public class CreateClinicDto
{
    /// <summary>
    /// Tên phòng khám.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [MaxLength(200, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Tên phòng khám")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Địa chỉ.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [MaxLength(500, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Địa chỉ")]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Quận / Huyện.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [MaxLength(100, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Quận / Huyện")]
    public string District { get; set; } = string.Empty;

    /// <summary>
    /// Thành phố / Tỉnh.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [MaxLength(100, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Thành phố")]
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Mã bưu chính.
    /// </summary>
    [MaxLength(10, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Mã bưu chính")]
    public string? PostalCode { get; set; }

    /// <summary>
    /// Vĩ độ (latitude).
    /// </summary>
    [Range(-90, 90, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Vĩ độ")]
    public decimal Latitude { get; set; }

    /// <summary>
    /// Kinh độ (longitude).
    /// </summary>
    [Range(-180, 180, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Kinh độ")]
    public decimal Longitude { get; set; }

    /// <summary>
    /// Số điện thoại.
    /// </summary>
    [Phone(ErrorMessage = "{0} không hợp lệ.")]
    [MaxLength(20, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Số điện thoại")]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Email liên hệ.
    /// </summary>
    [EmailAddress(ErrorMessage = "{0} không hợp lệ.")]
    [MaxLength(200, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    /// <summary>
    /// Đường dẫn hình ảnh phòng khám.
    /// </summary>
    [MaxLength(500, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Url(ErrorMessage = "{0} không phải đường dẫn hợp lệ.")]
    [Display(Name = "Hình ảnh")]
    public string? ImageUrl { get; set; }
}
