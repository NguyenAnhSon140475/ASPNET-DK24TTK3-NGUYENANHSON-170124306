using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.ViewModels;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface quản lý phòng khám.
/// </summary>
public interface IClinicService
{
    /// <summary>
    /// Lấy danh sách tất cả phòng khám.
    /// </summary>
    /// <returns>Danh sách phòng khám.</returns>
    Task<IEnumerable<ClinicViewModel>> GetAllClinicsAsync();

    /// <summary>
    /// Lấy thông tin phòng khám theo ID.
    /// </summary>
    /// <param name="id">ID phòng khám.</param>
    /// <returns>Thông tin phòng khám, null nếu không tìm thấy.</returns>
    Task<ClinicViewModel?> GetByIdAsync(int id);

    /// <summary>
    /// Tìm phòng khám gần vị trí chỉ định.
    /// </summary>
    /// <param name="latitude">Vĩ độ.</param>
    /// <param name="longitude">Kinh độ.</param>
    /// <param name="radiusKm">Bán kính tìm kiếm (km).</param>
    /// <returns>Danh sách phòng khám trong bán kính.</returns>
    Task<IEnumerable<ClinicViewModel>> GetNearbyAsync(decimal latitude, decimal longitude, double radiusKm = 10);

    /// <summary>
    /// Tạo phòng khám mới.
    /// </summary>
    /// <param name="dto">Dữ liệu tạo phòng khám.</param>
    /// <returns>Phòng khám vừa tạo.</returns>
    Task<ClinicViewModel> CreateClinicAsync(CreateClinicDto dto);

    /// <summary>
    /// Cập nhật thông tin phòng khám.
    /// </summary>
    /// <param name="id">ID phòng khám.</param>
    /// <param name="dto">Dữ liệu cập nhật.</param>
    /// <returns>True nếu cập nhật thành công.</returns>
    Task<bool> UpdateClinicAsync(int id, UpdateClinicDto dto);

    /// <summary>
    /// Xóa phòng khám.
    /// </summary>
    /// <param name="id">ID phòng khám.</param>
    /// <returns>True nếu xóa thành công.</returns>
    Task<bool> DeleteClinicAsync(int id);
}
