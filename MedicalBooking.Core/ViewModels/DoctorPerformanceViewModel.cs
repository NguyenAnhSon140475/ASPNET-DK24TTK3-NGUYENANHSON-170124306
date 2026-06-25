namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị hiệu suất làm việc của bác sĩ.
/// </summary>
public class DoctorPerformanceViewModel
{
    /// <summary>
    /// Mã hồ sơ bác sĩ.
    /// </summary>
    public int DoctorProfileId { get; set; }

    /// <summary>
    /// Họ tên bác sĩ.
    /// </summary>
    public string DoctorName { get; set; } = string.Empty;

    /// <summary>
    /// Chuyên khoa.
    /// </summary>
    public string Specialization { get; set; } = string.Empty;

    /// <summary>
    /// Tổng số cuộc hẹn.
    /// </summary>
    public int TotalAppointments { get; set; }

    /// <summary>
    /// Số cuộc hẹn đã hoàn thành.
    /// </summary>
    public int CompletedAppointments { get; set; }

    /// <summary>
    /// Doanh thu.
    /// </summary>
    public decimal Revenue { get; set; }

    /// <summary>
    /// Điểm đánh giá trung bình.
    /// </summary>
    public double AverageRating { get; set; }

    /// <summary>
    /// Tỷ lệ bệnh nhân không đến (%).
    /// </summary>
    public double NoShowRate { get; set; }
}
