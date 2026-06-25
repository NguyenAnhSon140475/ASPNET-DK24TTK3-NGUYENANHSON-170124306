namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel báo cáo doanh thu theo năm.
/// </summary>
public class RevenueReportViewModel
{
    /// <summary>
    /// Năm báo cáo.
    /// </summary>
    public int Year { get; set; }

    /// <summary>
    /// Doanh thu từng tháng trong năm.
    /// </summary>
    public IEnumerable<MonthlyRevenueItem> MonthlyRevenue { get; set; } = Enumerable.Empty<MonthlyRevenueItem>();

    /// <summary>
    /// Tổng doanh thu cả năm.
    /// </summary>
    public decimal TotalYearRevenue { get; set; }
}
