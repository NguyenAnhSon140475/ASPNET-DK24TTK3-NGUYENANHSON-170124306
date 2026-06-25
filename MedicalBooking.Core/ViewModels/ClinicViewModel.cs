namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị thông tin phòng khám.
/// </summary>
public class ClinicViewModel
{
    /// <summary>
    /// Mã phòng khám.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Tên phòng khám.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Địa chỉ.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Quận / Huyện.
    /// </summary>
    public string District { get; set; } = string.Empty;

    /// <summary>
    /// Thành phố / Tỉnh.
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Mã bưu chính.
    /// </summary>
    public string? PostalCode { get; set; }

    /// <summary>
    /// Vĩ độ (latitude).
    /// </summary>
    public decimal Latitude { get; set; }

    /// <summary>
    /// Kinh độ (longitude).
    /// </summary>
    public decimal Longitude { get; set; }

    /// <summary>
    /// Số điện thoại.
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Email liên hệ.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Đường dẫn hình ảnh phòng khám.
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Phòng khám đang hoạt động hay không.
    /// </summary>
    public bool IsActive { get; set; }
}
