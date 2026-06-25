using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Dịch vụ quản lý hồ sơ bệnh án bao gồm tạo mới, cập nhật và tra cứu.
/// </summary>
public class MedicalRecordService : IMedicalRecordService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<MedicalRecordService> _logger;

    /// <summary>
    /// Khởi tạo MedicalRecordService.
    /// </summary>
    /// <param name="unitOfWork">Unit of Work.</param>
    /// <param name="logger">Logger.</param>
    public MedicalRecordService(IUnitOfWork unitOfWork, ILogger<MedicalRecordService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<MedicalRecordViewModel> CreateRecordAsync(CreateMedicalRecordDto dto)
    {
        var record = new MedicalRecord
        {
            AppointmentId = dto.AppointmentId,
            Diagnosis = dto.Diagnosis,
            Examination = dto.Examination,
            LabResults = dto.LabResults,
            Recommendations = dto.Recommendations,
            IsConfidential = dto.IsConfidential,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _unitOfWork.Repository<MedicalRecord>().AddAsync(record);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Hồ sơ bệnh án {RecordId} đã được tạo cho lịch hẹn {AppointmentId}.",
            created.Id, dto.AppointmentId);

        return MapToViewModel(created);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateRecordAsync(int id, UpdateMedicalRecordDto dto)
    {
        var record = await _unitOfWork.Repository<MedicalRecord>()
            .Query()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null)
        {
            _logger.LogWarning("Không tìm thấy hồ sơ bệnh án với ID {RecordId}.", id);
            return false;
        }

        // Partial update: only overwrite non-null fields
        if (dto.Diagnosis != null) record.Diagnosis = dto.Diagnosis;
        if (dto.Examination != null) record.Examination = dto.Examination;
        if (dto.LabResults != null) record.LabResults = dto.LabResults;
        if (dto.Recommendations != null) record.Recommendations = dto.Recommendations;
        if (dto.IsConfidential.HasValue) record.IsConfidential = dto.IsConfidential.Value;

        await _unitOfWork.Repository<MedicalRecord>().UpdateAsync(record);
        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Hồ sơ bệnh án {RecordId} đã được cập nhật.", id);
        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<MedicalRecordViewModel>> GetByAppointmentAsync(int appointmentId)
    {
        var records = await _unitOfWork.Repository<MedicalRecord>()
            .Query()
            .Where(r => r.AppointmentId == appointmentId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return records.Select(MapToViewModel);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<MedicalRecordViewModel>> GetByPatientAsync(string patientId)
    {
        // Traverse through Appointment to reach patient
        var records = await _unitOfWork.Repository<MedicalRecord>()
            .Query()
            .Include(r => r.Appointment)
            .Where(r => r.Appointment.PatientId == patientId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return records.Select(MapToViewModel);
    }

    /// <inheritdoc />
    public async Task<MedicalRecordViewModel?> GetByIdAsync(int id)
    {
        var record = await _unitOfWork.Repository<MedicalRecord>()
            .Query()
            .FirstOrDefaultAsync(r => r.Id == id);

        return record == null ? null : MapToViewModel(record);
    }

    // ─── Private Helpers ─────────────────────────────────────────────────────

    /// <summary>
    /// Ánh xạ entity MedicalRecord sang MedicalRecordViewModel.
    /// </summary>
    private static MedicalRecordViewModel MapToViewModel(MedicalRecord record) => new()
    {
        Id = record.Id,
        AppointmentId = record.AppointmentId,
        Diagnosis = record.Diagnosis,
        Examination = record.Examination,
        LabResults = record.LabResults,
        Recommendations = record.Recommendations,
        IsConfidential = record.IsConfidential,
        CreatedAt = record.CreatedAt
    };
}
