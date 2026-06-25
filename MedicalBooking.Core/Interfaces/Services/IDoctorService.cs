using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.ViewModels;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface quản lý hồ sơ và thông tin bác sĩ.
/// </summary>
public interface IDoctorService
{
    /// <summary>
    /// Lấy hồ sơ bác sĩ theo ID hồ sơ.
    /// </summary>
    /// <param name="id">ID hồ sơ bác sĩ.</param>
    /// <returns>Hồ sơ bác sĩ, null nếu không tìm thấy.</returns>
    Task<DoctorProfileViewModel?> GetDoctorProfileAsync(int id);

    /// <summary>
    /// Lấy hồ sơ bác sĩ theo ID người dùng (Identity).
    /// </summary>
    /// <param name="userId">ID người dùng.</param>
    /// <returns>Hồ sơ bác sĩ, null nếu không tìm thấy.</returns>
    Task<DoctorProfileViewModel?> GetDoctorProfileByUserIdAsync(string userId);

    /// <summary>
    /// Tìm kiếm bác sĩ theo nhiều tiêu chí với phân trang.
    /// </summary>
    /// <param name="specialization">Chuyên khoa (tùy chọn).</param>
    /// <param name="city">Thành phố (tùy chọn).</param>
    /// <param name="maxFee">Phí khám tối đa (tùy chọn).</param>
    /// <param name="page">Số trang.</param>
    /// <param name="pageSize">Số lượng bản ghi mỗi trang.</param>
    /// <returns>Danh sách bác sĩ phù hợp.</returns>
    Task<IEnumerable<DoctorListViewModel>> SearchDoctorsAsync(
        string? keyword,
        string? specialization,
        string? city,
        decimal? maxFee,
        int page,
        int pageSize);

    /// <summary>
    /// Lấy danh sách bác sĩ nổi bật.
    /// </summary>
    /// <param name="count">Số lượng bác sĩ cần lấy.</param>
    /// <returns>Danh sách bác sĩ nổi bật.</returns>
    Task<IEnumerable<DoctorListViewModel>> GetFeaturedDoctorsAsync(int count = 6);

    /// <summary>
    /// Cập nhật hồ sơ bác sĩ.
    /// </summary>
    /// <param name="id">ID hồ sơ bác sĩ.</param>
    /// <param name="dto">Dữ liệu cập nhật.</param>
    /// <returns>True nếu cập nhật thành công.</returns>
    Task<bool> UpdateDoctorProfileAsync(int id, UpdateDoctorProfileDto dto);

    /// <summary>
    /// Xác minh (duyệt) hồ sơ bác sĩ.
    /// </summary>
    /// <param name="id">ID hồ sơ bác sĩ.</param>
    /// <returns>True nếu xác minh thành công.</returns>
    Task<bool> VerifyDoctorAsync(int id);

    /// <summary>
    /// Từ chối hồ sơ bác sĩ.
    /// </summary>
    /// <param name="id">ID hồ sơ bác sĩ.</param>
    /// <returns>True nếu từ chối thành công.</returns>
    Task<bool> RejectDoctorAsync(int id);

    /// <summary>
    /// Lấy danh sách bác sĩ đang chờ xác minh.
    /// </summary>
    /// <returns>Danh sách bác sĩ chờ duyệt.</returns>
    Task<IEnumerable<DoctorListViewModel>> GetPendingVerificationAsync();

    /// <summary>
    /// Lấy danh sách tất cả chuyên khoa.
    /// </summary>
    /// <returns>Danh sách tên chuyên khoa.</returns>
    Task<IEnumerable<string>> GetSpecializationsAsync();
}
