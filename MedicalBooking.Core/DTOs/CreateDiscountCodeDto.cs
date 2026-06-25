using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.DTOs;

/// <summary>
/// DTO tạo mã giảm giá mới.
/// </summary>
public class CreateDiscountCodeDto
{
    /// <summary>
    /// Mã giảm giá.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [MaxLength(50, ErrorMessage = "{0} không được vượt quá {1} ký tự.")]
    [Display(Name = "Mã giảm giá")]
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Phần trăm giảm giá (0 – 100).
    /// </summary>
    [Range(0, 100, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Phần trăm giảm")]
    public decimal DiscountPercent { get; set; }

    /// <summary>
    /// Số tiền giảm cố định.
    /// </summary>
    [Range(0, 50_000_000, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Số tiền giảm")]
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Số lần sử dụng tối đa.
    /// </summary>
    [Range(1, 100_000, ErrorMessage = "{0} phải từ {1} đến {2}.")]
    [Display(Name = "Số lần sử dụng tối đa")]
    public int MaxUses { get; set; }

    /// <summary>
    /// Ngày bắt đầu hiệu lực.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Ngày bắt đầu")]
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// Ngày hết hạn.
    /// </summary>
    [Required(ErrorMessage = "{0} là bắt buộc.")]
    [Display(Name = "Ngày hết hạn")]
    public DateTime ValidTo { get; set; }
}
