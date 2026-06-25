using MedicalBooking.Core.ViewModels;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface quản lý khung giờ khám bệnh.
/// </summary>
public interface ISlotService
{
    /// <summary>
    /// Lấy danh sách khung giờ khả dụng của bác sĩ trong ngày.
    /// </summary>
    /// <param name="doctorProfileId">ID hồ sơ bác sĩ.</param>
    /// <param name="date">Ngày cần xem khung giờ.</param>
    /// <returns>Danh sách khung giờ.</returns>
    Task<IEnumerable<TimeSlotViewModel>> GetTimeSlotsAsync(int doctorProfileId, DateTime date);

    /// <summary>
    /// Đặt giữ khung giờ khi bệnh nhân chọn (trước khi thanh toán).
    /// </summary>
    /// <param name="slotId">ID khung giờ.</param>
    /// <returns>True nếu đặt giữ thành công.</returns>
    Task<bool> ReserveSlotAsync(int slotId);

    /// <summary>
    /// Giải phóng khung giờ đã đặt giữ (khi hết thời gian chờ thanh toán hoặc hủy).
    /// </summary>
    /// <param name="slotId">ID khung giờ.</param>
    /// <returns>True nếu giải phóng thành công.</returns>
    Task<bool> ReleaseSlotAsync(int slotId);

    /// <summary>
    /// Tự động tạo các khung giờ dựa trên lịch làm việc của bác sĩ.
    /// </summary>
    /// <param name="doctorScheduleId">ID lịch làm việc bác sĩ.</param>
    Task GenerateTimeSlotsAsync(int doctorScheduleId);
}
