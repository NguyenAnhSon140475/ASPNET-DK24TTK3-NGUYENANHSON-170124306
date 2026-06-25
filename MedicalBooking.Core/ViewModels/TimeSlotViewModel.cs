namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị một khung giờ khám bệnh.
/// </summary>
public class TimeSlotViewModel
{
    /// <summary>
    /// Mã khung giờ.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ngày giờ bắt đầu của khung giờ.
    /// </summary>
    public DateTime SlotDateTime { get; set; }

    /// <summary>
    /// Số lượng chỗ còn trống.
    /// </summary>
    public int AvailableSlots { get; set; }

    /// <summary>
    /// Số lượng chỗ đã được đặt.
    /// </summary>
    public int ReservedSlots { get; set; }

    /// <summary>
    /// Khung giờ có đang hoạt động không.
    /// </summary>
    public bool IsActive { get; set; }

    /// <summary>
    /// Khung giờ đã đầy chưa.
    /// </summary>
    public bool IsFull => AvailableSlots <= 0;

    /// <summary>
    /// Hiển thị giờ dạng "HH:mm".
    /// </summary>
    public string TimeDisplay => SlotDateTime.ToString("HH:mm");
}
