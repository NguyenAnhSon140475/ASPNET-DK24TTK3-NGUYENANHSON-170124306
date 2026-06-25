using MedicalBooking.Core.ViewModels;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface tạo báo cáo và thống kê.
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Lấy báo cáo doanh thu theo tháng trong năm.
    /// </summary>
    /// <param name="year">Năm cần thống kê.</param>
    /// <returns>Báo cáo doanh thu.</returns>
    Task<RevenueReportViewModel> GetRevenueByMonthAsync(int year);

    /// <summary>
    /// Lấy thống kê lịch hẹn trong khoảng thời gian.
    /// </summary>
    /// <param name="from">Ngày bắt đầu.</param>
    /// <param name="to">Ngày kết thúc.</param>
    /// <returns>Thống kê lịch hẹn.</returns>
    Task<AppointmentStatsViewModel> GetAppointmentStatsAsync(DateTime from, DateTime to);

    /// <summary>
    /// Lấy báo cáo hiệu suất bác sĩ trong khoảng thời gian.
    /// </summary>
    /// <param name="from">Ngày bắt đầu.</param>
    /// <param name="to">Ngày kết thúc.</param>
    /// <returns>Danh sách hiệu suất từng bác sĩ.</returns>
    Task<IEnumerable<DoctorPerformanceViewModel>> GetDoctorPerformanceAsync(DateTime from, DateTime to);

    /// <summary>
    /// Lấy tổng hợp dữ liệu cho dashboard admin.
    /// </summary>
    /// <returns>Dữ liệu tổng hợp dashboard.</returns>
    Task<DashboardSummaryViewModel> GetDashboardSummaryAsync();

    /// <summary>
    /// Xuất báo cáo tổng hợp dạng PDF.
    /// </summary>
    /// <param name="from">Ngày bắt đầu.</param>
    /// <param name="to">Ngày kết thúc.</param>
    /// <returns>Nội dung file PDF dạng byte array.</returns>
    Task<byte[]> ExportReportPdfAsync(DateTime from, DateTime to);
}
