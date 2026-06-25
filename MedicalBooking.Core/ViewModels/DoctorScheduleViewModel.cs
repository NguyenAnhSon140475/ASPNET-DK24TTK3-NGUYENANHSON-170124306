namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị lịch làm việc của bác sĩ trong một ngày.
/// </summary>
public class DoctorScheduleViewModel
{
    /// <summary>
    /// Mã lịch làm việc.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Ngày làm việc.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Giờ bắt đầu.
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// Giờ kết thúc.
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// Thời lượng mỗi slot (phút).
    /// </summary>
    public int SlotDurationMinutes { get; set; }

    /// <summary>
    /// Số bệnh nhân tối đa mỗi slot.
    /// </summary>
    public int MaxPatientsPerSlot { get; set; }

    /// <summary>
    /// Lịch này còn mở đặt hay không.
    /// </summary>
    public bool IsOpen { get; set; }

    /// <summary>
    /// Danh sách các khung giờ cụ thể (nếu đã tạo).
    /// </summary>
    public IEnumerable<TimeSlotViewModel>? TimeSlots { get; set; }
}
