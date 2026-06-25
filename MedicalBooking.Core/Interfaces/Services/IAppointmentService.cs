using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Enums;
using MedicalBooking.Core.ViewModels;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface quản lý lịch hẹn khám bệnh.
/// </summary>
public interface IAppointmentService
{
    /// <summary>
    /// Tạo lịch hẹn mới.
    /// </summary>
    /// <param name="dto">Dữ liệu tạo lịch hẹn.</param>
    /// <returns>Chi tiết lịch hẹn vừa tạo.</returns>
    Task<AppointmentDetailViewModel> CreateAppointmentAsync(CreateAppointmentDto dto);

    /// <summary>
    /// Lấy danh sách lịch hẹn của bệnh nhân.
    /// </summary>
    /// <param name="patientId">ID người dùng (Identity) của bệnh nhân.</param>
    /// <returns>Danh sách lịch hẹn.</returns>
    Task<IEnumerable<AppointmentListViewModel>> GetByPatientAsync(string patientId);

    /// <summary>
    /// Lấy danh sách lịch hẹn của bác sĩ.
    /// </summary>
    /// <param name="doctorProfileId">ID hồ sơ bác sĩ.</param>
    /// <returns>Danh sách lịch hẹn.</returns>
    Task<IEnumerable<AppointmentListViewModel>> GetByDoctorAsync(int doctorProfileId);

    /// <summary>
    /// Lấy chi tiết lịch hẹn theo ID.
    /// </summary>
    /// <param name="id">ID lịch hẹn.</param>
    /// <returns>Chi tiết lịch hẹn, null nếu không tìm thấy.</returns>
    Task<AppointmentDetailViewModel?> GetByIdAsync(int id);

    /// <summary>
    /// Cập nhật trạng thái lịch hẹn.
    /// </summary>
    /// <param name="id">ID lịch hẹn.</param>
    /// <param name="status">Trạng thái mới.</param>
    /// <returns>True nếu cập nhật thành công.</returns>
    Task<bool> UpdateStatusAsync(int id, AppointmentStatus status);

    /// <summary>
    /// Hủy lịch hẹn bởi người dùng.
    /// </summary>
    /// <param name="id">ID lịch hẹn.</param>
    /// <param name="userId">ID người dùng thực hiện hủy.</param>
    /// <returns>True nếu hủy thành công.</returns>
    Task<bool> CancelAppointmentAsync(int id, string userId);

    /// <summary>
    /// Lấy danh sách lịch hẹn hôm nay, có thể lọc theo phòng khám.
    /// </summary>
    /// <param name="clinicId">ID phòng khám (tùy chọn).</param>
    /// <returns>Danh sách lịch hẹn hôm nay.</returns>
    Task<IEnumerable<AppointmentListViewModel>> GetTodayAppointmentsAsync(int? clinicId = null);

    /// <summary>
    /// Lấy tất cả lịch hẹn có phân trang.
    /// </summary>
    /// <param name="page">Số trang (bắt đầu từ 1).</param>
    /// <param name="pageSize">Số lượng bản ghi mỗi trang.</param>
    /// <returns>Danh sách lịch hẹn.</returns>
    Task<IEnumerable<AppointmentListViewModel>> GetAllAsync(int page, int pageSize);

    /// <summary>
    /// Lấy tổng số lịch hẹn.
    /// </summary>
    /// <returns>Tổng số lịch hẹn.</returns>
    Task<int> GetTotalCountAsync();
}
