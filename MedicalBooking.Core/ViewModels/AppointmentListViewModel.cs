using MedicalBooking.Core.Enums;

namespace MedicalBooking.Core.ViewModels;

/// <summary>
/// ViewModel hiển thị cuộc hẹn trong danh sách.
/// </summary>
public class AppointmentListViewModel
{
    /// <summary>
    /// Mã cuộc hẹn.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Tên bệnh nhân.
    /// </summary>
    public string PatientName { get; set; } = string.Empty;

    /// <summary>
    /// Tên bác sĩ.
    /// </summary>
    public string DoctorName { get; set; } = string.Empty;

    /// <summary>
    /// Chuyên khoa.
    /// </summary>
    public string Specialization { get; set; } = string.Empty;

    /// <summary>
    /// Ngày khám.
    /// </summary>
    public DateTime AppointmentDate { get; set; }

    /// <summary>
    /// Giờ khám.
    /// </summary>
    public TimeSpan AppointmentTime { get; set; }

    /// <summary>
    /// Tên phòng khám.
    /// </summary>
    public string ClinicName { get; set; } = string.Empty;

    /// <summary>
    /// Trạng thái cuộc hẹn.
    /// </summary>
    public AppointmentStatus Status { get; set; }

    /// <summary>
    /// Tổng phí khám.
    /// </summary>
    public decimal TotalFee { get; set; }

    /// <summary>
    /// Số tiền bệnh nhân phải trả (sau bảo hiểm / giảm giá).
    /// </summary>
    public decimal PatientPays { get; set; }

    /// <summary>
    /// Ngày tạo cuộc hẹn.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
