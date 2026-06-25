using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.ViewModels;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface quản lý đánh giá bác sĩ.
/// </summary>
public interface IReviewService
{
    /// <summary>
    /// Tạo đánh giá mới.
    /// </summary>
    /// <param name="dto">Dữ liệu tạo đánh giá.</param>
    /// <returns>Đánh giá vừa tạo.</returns>
    Task<ReviewViewModel> CreateReviewAsync(CreateReviewDto dto);

    /// <summary>
    /// Duyệt đánh giá.
    /// </summary>
    /// <param name="id">ID đánh giá.</param>
    /// <returns>True nếu duyệt thành công.</returns>
    Task<bool> ApproveReviewAsync(int id);

    /// <summary>
    /// Từ chối đánh giá.
    /// </summary>
    /// <param name="id">ID đánh giá.</param>
    /// <param name="reason">Lý do từ chối.</param>
    /// <returns>True nếu từ chối thành công.</returns>
    Task<bool> RejectReviewAsync(int id, string reason);

    /// <summary>
    /// Lấy danh sách đánh giá của bác sĩ.
    /// </summary>
    /// <param name="doctorProfileId">ID hồ sơ bác sĩ.</param>
    /// <returns>Danh sách đánh giá.</returns>
    Task<IEnumerable<ReviewViewModel>> GetByDoctorAsync(int doctorProfileId);

    /// <summary>
    /// Lấy đánh giá theo lịch hẹn.
    /// </summary>
    /// <param name="appointmentId">ID lịch hẹn.</param>
    /// <returns>Danh sách đánh giá của lịch hẹn.</returns>
    Task<IEnumerable<ReviewViewModel>> GetByAppointmentAsync(int appointmentId);

    /// <summary>
    /// Lấy danh sách đánh giá đang chờ duyệt.
    /// </summary>
    /// <returns>Danh sách đánh giá chờ duyệt.</returns>
    Task<IEnumerable<ReviewViewModel>> GetPendingReviewsAsync();

    /// <summary>
    /// Tính điểm đánh giá trung bình của bác sĩ.
    /// </summary>
    /// <param name="doctorProfileId">ID hồ sơ bác sĩ.</param>
    /// <returns>Điểm trung bình.</returns>
    Task<double> GetAverageRatingAsync(int doctorProfileId);
}
