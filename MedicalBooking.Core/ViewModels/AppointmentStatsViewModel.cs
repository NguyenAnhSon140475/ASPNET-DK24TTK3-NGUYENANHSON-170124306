namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel thống kê cuộc hẹn với tỷ lệ hoàn thành, hủy, không đến.
/// </summary>
public class AppointmentStatsViewModel
{
    /// <summary>
    /// Tổng số cuộc hẹn.
    /// </summary>
    public int TotalAppointments { get; set; }

    /// <summary>
    /// Số cuộc hẹn đã hoàn thành.
    /// </summary>
    public int CompletedAppointments { get; set; }

    /// <summary>
    /// Số cuộc hẹn đã hủy.
    /// </summary>
    public int CancelledAppointments { get; set; }

    /// <summary>
    /// Số cuộc hẹn không đến.
    /// </summary>
    public int NoShowAppointments { get; set; }

    /// <summary>
    /// Tỷ lệ hoàn thành (%).
    /// </summary>
    public double CompletionRate { get; set; }

    /// <summary>
    /// Tỷ lệ hủy (%).
    /// </summary>
    public double CancellationRate { get; set; }

    /// <summary>
    /// Tỷ lệ không đến (%).
    /// </summary>
    public double NoShowRate { get; set; }
}
