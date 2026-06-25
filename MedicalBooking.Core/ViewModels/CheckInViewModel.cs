using MedicalBooking.Core.Enums;

namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel cho lễ tân check-in bệnh nhân.
/// </summary>
public class CheckInViewModel
{
    /// <summary>
    /// Mã cuộc hẹn.
    /// </summary>
    public int AppointmentId { get; set; }

    /// <summary>
    /// Tên bệnh nhân.
    /// </summary>
    public string PatientName { get; set; } = string.Empty;

    /// <summary>
    /// Số điện thoại bệnh nhân.
    /// </summary>
    public string? PatientPhone { get; set; }

    /// <summary>
    /// Tên bác sĩ.
    /// </summary>
    public string DoctorName { get; set; } = string.Empty;

    /// <summary>
    /// Giờ hẹn khám.
    /// </summary>
    public TimeSpan AppointmentTime { get; set; }

    /// <summary>
    /// Trạng thái cuộc hẹn hiện tại.
    /// </summary>
    public AppointmentStatus Status { get; set; }

    /// <summary>
    /// Bệnh nhân đã check-in hay chưa.
    /// </summary>
    public bool IsCheckedIn { get; set; }
}
