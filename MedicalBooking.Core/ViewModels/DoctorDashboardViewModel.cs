namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel tổng hợp dữ liệu cho bảng điều khiển bác sĩ (Doctor Dashboard).
/// </summary>
public class DoctorDashboardViewModel
{
    /// <summary>
    /// Số cuộc hẹn hôm nay.
    /// </summary>
    public int TodayAppointments { get; set; }

    /// <summary>
    /// Doanh thu tháng hiện tại.
    /// </summary>
    public decimal MonthlyRevenue { get; set; }

    /// <summary>
    /// Điểm đánh giá trung bình.
    /// </summary>
    public double AverageRating { get; set; }

    /// <summary>
    /// Tổng số bệnh nhân đã khám.
    /// </summary>
    public int TotalPatients { get; set; }

    /// <summary>
    /// Lịch khám hôm nay.
    /// </summary>
    public IEnumerable<AppointmentListViewModel> TodaySchedule { get; set; } = Enumerable.Empty<AppointmentListViewModel>();

    /// <summary>
    /// Doanh thu theo tuần (dùng lại <see cref="MonthlyRevenueItem"/> với nhãn ngày).
    /// </summary>
    public IEnumerable<MonthlyRevenueItem> WeeklyRevenue { get; set; } = Enumerable.Empty<MonthlyRevenueItem>();
}
