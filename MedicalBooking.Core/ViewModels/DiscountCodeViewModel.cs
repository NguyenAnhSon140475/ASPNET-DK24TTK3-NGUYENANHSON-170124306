namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị thông tin mã giảm giá.
/// </summary>
public class DiscountCodeViewModel
{
    /// <summary>
    /// Mã định danh.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Mã giảm giá.
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// Phần trăm giảm giá.
    /// </summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>
    /// Số tiền giảm cố định.
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Số lần sử dụng tối đa.
    /// </summary>
    public int MaxUses { get; set; }

    /// <summary>
    /// Số lần đã sử dụng.
    /// </summary>
    public int CurrentUses { get; set; }

    /// <summary>
    /// Ngày bắt đầu hiệu lực.
    /// </summary>
    public DateTime ValidFrom { get; set; }

    /// <summary>
    /// Ngày hết hạn.
    /// </summary>
    public DateTime ValidTo { get; set; }

    /// <summary>
    /// Mã đang hoạt động hay không.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Mã đã hết hạn hay chưa.
    /// </summary>
    public bool IsExpired => ValidTo < DateTime.UtcNow;
}
