namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel tổng hợp dữ liệu cho bảng điều khiển quản trị (Admin Dashboard).
/// </summary>
public class DashboardSummaryViewModel
{
    /// <summary>
    /// Tổng doanh thu toàn hệ thống.
    /// </summary>
    public decimal TotalRevenue { get; set; }

    /// <summary>
    /// Tổng số cuộc hẹn.
    /// </summary>
    public int TotalAppointments { get; set; }

    /// <summary>
    /// Tổng số bác sĩ.
    /// </summary>
    public int TotalDoctors { get; set; }

    /// <summary>
    /// Tổng số bệnh nhân.
    /// </summary>
    public int TotalPatients { get; set; }

    /// <summary>
    /// Số lượng yêu cầu xác minh đang chờ duyệt.
    /// </summary>
    public int PendingVerifications { get; set; }

    /// <summary>
    /// Số cuộc hẹn trong ngày hôm nay.
    /// </summary>
    public int TodayAppointments { get; set; }

    /// <summary>
    /// Doanh thu tháng hiện tại.
    /// </summary>
    public decimal MonthlyRevenue { get; set; }

    /// <summary>
    /// Doanh thu theo từng tháng.
    /// </summary>
    public IEnumerable<MonthlyRevenueItem> RevenueByMonth { get; set; } = Enumerable.Empty<MonthlyRevenueItem>();

    /// <summary>
    /// Thống kê cuộc hẹn theo chuyên khoa.
    /// </summary>
    public IEnumerable<SpecializationStatItem> AppointmentsBySpecialization { get; set; } = Enumerable.Empty<SpecializationStatItem>();
}

/// <summary>
/// Doanh thu của một tháng cụ thể.
/// </summary>
public class MonthlyRevenueItem
{
    /// <summary>
    /// Tháng (1 – 12) hoặc nhãn hiển thị.
    /// </summary>
    public string Month { get; set; } = string.Empty;

    /// <summary>
    /// Tổng doanh thu trong tháng.
    /// </summary>
    public decimal Amount { get; set; }
}

/// <summary>
/// Thống kê cuộc hẹn theo chuyên khoa.
/// </summary>
public class SpecializationStatItem
{
    /// <summary>
    /// Tên chuyên khoa.
    /// </summary>
    public string Specialization { get; set; } = string.Empty;

    /// <summary>
    /// Số lượng cuộc hẹn.
    /// </summary>
    public int Count { get; set; }
}
