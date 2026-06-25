using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.ViewModels;

namespace MedicalBooking.Core.Interfaces.Services;

/// <summary>
/// Service interface quản lý hồ sơ bệnh án.
/// </summary>
public interface IMedicalRecordService
{
    /// <summary>
    /// Tạo hồ sơ bệnh án mới.
    /// </summary>
    /// <param name="dto">Dữ liệu tạo hồ sơ bệnh án.</param>
    /// <returns>Hồ sơ bệnh án vừa tạo.</returns>
    Task<MedicalRecordViewModel> CreateRecordAsync(CreateMedicalRecordDto dto);

    /// <summary>
    /// Cập nhật hồ sơ bệnh án.
    /// </summary>
    /// <param name="id">ID hồ sơ bệnh án.</param>
    /// <param name="dto">Dữ liệu cập nhật.</param>
    /// <returns>True nếu cập nhật thành công.</returns>
    Task<bool> UpdateRecordAsync(int id, UpdateMedicalRecordDto dto);

    /// <summary>
    /// Lấy hồ sơ bệnh án theo lịch hẹn.
    /// </summary>
    /// <param name="appointmentId">ID lịch hẹn.</param>
    /// <returns>Danh sách hồ sơ bệnh án của lịch hẹn.</returns>
    Task<IEnumerable<MedicalRecordViewModel>> GetByAppointmentAsync(int appointmentId);

    /// <summary>
    /// Lấy tất cả hồ sơ bệnh án của bệnh nhân.
    /// </summary>
    /// <param name="patientId">ID người dùng (Identity) của bệnh nhân.</param>
    /// <returns>Danh sách hồ sơ bệnh án.</returns>
    Task<IEnumerable<MedicalRecordViewModel>> GetByPatientAsync(string patientId);

    /// <summary>
    /// Lấy hồ sơ bệnh án theo ID.
    /// </summary>
    /// <param name="id">ID hồ sơ bệnh án.</param>
    /// <returns>Hồ sơ bệnh án, null nếu không tìm thấy.</returns>
    Task<MedicalRecordViewModel?> GetByIdAsync(int id);
}
