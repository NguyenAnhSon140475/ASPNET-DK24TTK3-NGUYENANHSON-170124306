using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Web.ViewModels;

/// <summary>
/// ViewModel hiển thị cấu hình hệ thống trong danh sách.
/// </summary>
public class SystemSettingViewModel
{
    /// <summary>Mã cấu hình.</summary>
    public int Id { get; set; }

    /// <summary>Khóa cấu hình.</summary>
    [Required(ErrorMessage = "Khóa cấu hình không được để trống.")]
    [MaxLength(200, ErrorMessage = "Khóa không được vượt quá 200 ký tự.")]
    [Display(Name = "Khóa cấu hình (Key)")]
    public string Key { get; set; } = string.Empty;

    /// <summary>Giá trị cấu hình.</summary>
    [Required(ErrorMessage = "Giá trị không được để trống.")]
    [MaxLength(2000, ErrorMessage = "Giá trị không được vượt quá 2000 ký tự.")]
    [Display(Name = "Giá trị (Value)")]
    public string Value { get; set; } = string.Empty;

    /// <summary>Mô tả mục đích của cấu hình.</summary>
    [MaxLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }
}

/// <summary>
/// ViewModel dùng cho form chỉnh sửa cấu hình hệ thống.
/// </summary>
public class SystemSettingEditViewModel
{
    /// <summary>Mã cấu hình (bắt buộc khi chỉnh sửa).</summary>
    public int Id { get; set; }

    /// <summary>Khóa cấu hình.</summary>
    [Required(ErrorMessage = "Khóa cấu hình không được để trống.")]
    [MaxLength(200, ErrorMessage = "Khóa không được vượt quá 200 ký tự.")]
    [Display(Name = "Khóa cấu hình (Key)")]
    public string Key { get; set; } = string.Empty;

    /// <summary>Giá trị cấu hình.</summary>
    [Required(ErrorMessage = "Giá trị không được để trống.")]
    [MaxLength(2000, ErrorMessage = "Giá trị không được vượt quá 2000 ký tự.")]
    [Display(Name = "Giá trị (Value)")]
    public string Value { get; set; } = string.Empty;

    /// <summary>Mô tả mục đích của cấu hình.</summary>
    [MaxLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
    [Display(Name = "Mô tả")]
    public string? Description { get; set; }
}
