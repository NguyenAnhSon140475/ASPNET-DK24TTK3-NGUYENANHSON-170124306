namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị đơn thuốc.
/// </summary>
public class PrescriptionViewModel
{
    /// <summary>
    /// Mã đơn thuốc.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Mã cuộc hẹn liên quan.
    /// </summary>
    public int AppointmentId { get; set; }

    /// <summary>
    /// Danh sách thuốc dạng JSON.
    /// </summary>
    public string Medications { get; set; } = string.Empty;

    /// <summary>
    /// Cảnh báo / lưu ý khi sử dụng thuốc.
    /// </summary>
    public string? Warnings { get; set; }

    /// <summary>
    /// Ngày kê đơn.
    /// </summary>
    public DateTime IssuedAt { get; set; }

    /// <summary>
    /// Hạn tái khám / mua lại thuốc.
    /// </summary>
    public DateTime? RefillUntil { get; set; }
}
