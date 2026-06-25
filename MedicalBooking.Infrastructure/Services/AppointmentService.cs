using AutoMapper;
using MedicalBooking.Core.DTOs;
using MedicalBooking.Core.Entities;
using MedicalBooking.Core.Enums;
using MedicalBooking.Core.Interfaces;
using MedicalBooking.Core.Interfaces.Services;
using MedicalBooking.Core.ViewModels;


using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace MedicalBooking.Infrastructure.Services;

/// <summary>
/// Service for managing appointments including creation, cancellation, and status updates.
/// </summary>
public class AppointmentService : IAppointmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISlotService _slotService;
    private readonly IMapper _mapper;
    private readonly INotificationService _notificationService;

    private readonly ILogger<AppointmentService> _logger;

    public AppointmentService(
        IUnitOfWork unitOfWork,
        ISlotService slotService,
        IMapper mapper,
        INotificationService notificationService,
        ILogger<AppointmentService> logger)
    {
        _unitOfWork = unitOfWork;
        _slotService = slotService;
        _mapper = mapper;
        _notificationService = notificationService;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<AppointmentDetailViewModel> CreateAppointmentAsync(CreateAppointmentDto dto)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // 1. Reserve the time slot (with optimistic concurrency)
            var slotReserved = await _slotService.ReserveSlotAsync(dto.TimeSlotId);
            if (!slotReserved)
            {
                throw new InvalidOperationException("Khung giờ này đã được đặt bởi người khác. Vui lòng chọn khung giờ khác.");
            }

            // 2. Get doctor's consultation fee
            var doctor = await _unitOfWork.Repository<DoctorProfile>()
                .Query()
                .Include(d => d.User)
                .FirstOrDefaultAsync(d => d.Id == dto.DoctorProfileId);

            if (doctor == null)
                throw new InvalidOperationException("Không tìm thấy bác sĩ.");

            // 3. Calculate fees
            var totalFee = doctor.ConsultationFee;
            var insuranceCoverage = dto.InsuranceCoverage;
            var insurancePays = totalFee * (insuranceCoverage / 100m);
            var patientPays = totalFee - insurancePays;

            // 4. Apply discount code if provided
            if (!string.IsNullOrEmpty(dto.DiscountCode))
            {
                var discount = await _unitOfWork.Repository<DiscountCode>()
                    .Query()
                    .FirstOrDefaultAsync(dc => dc.Code == dto.DiscountCode
                                               && dc.IsActive
                                               && dc.ValidFrom <= DateTime.UtcNow
                                               && dc.ValidTo >= DateTime.UtcNow
                                               && dc.CurrentUses < dc.MaxUses);

                if (discount != null)
                {
                    var discountAmount = discount.DiscountPercent > 0
                        ? patientPays * (discount.DiscountPercent / 100m)
                        : discount.DiscountAmount;

                    patientPays = Math.Max(0, patientPays - discountAmount);

                    // Increment usage
                    discount.CurrentUses++;
                    await _unitOfWork.Repository<DiscountCode>().UpdateAsync(discount);
                }
            }

            // 5. Create appointment
            var appointment = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorProfileId = dto.DoctorProfileId,
                TimeSlotId = dto.TimeSlotId,
                ClinicId = dto.ClinicId,
                Symptoms = dto.Symptoms ?? string.Empty,
                InsuranceNumber = dto.InsuranceNumber,
                InsuranceCoverage = insuranceCoverage,
                TotalFee = totalFee,
                PatientPays = patientPays,
                InsurancePays = insurancePays,
                Status = AppointmentStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            var createdAppointment = await _unitOfWork.Repository<Appointment>().AddAsync(appointment);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            _logger.LogInformation(
                "Appointment {AppointmentId} created. Patient: {PatientId}, Doctor: {DoctorId}, Slot: {SlotId}, Fee: {Fee}",
                createdAppointment.Id, dto.PatientId, dto.DoctorProfileId, dto.TimeSlotId, patientPays);

            // Notify Doctor
            if (doctor.User != null && !string.IsNullOrEmpty(doctor.UserId))
            {
                var message = $"Bạn có một lịch hẹn mới từ bệnh nhân mã {dto.PatientId}";
                await _notificationService.LogNotificationAsync(doctor.UserId, "Lịch hẹn mới", message, NotificationType.AppointmentConfirmation);
                await _notificationService.PushSignalRAsync(doctor.UserId, "Lịch hẹn mới", message);
            }

            // Return detailed view model
            return await GetByIdAsync(createdAppointment.Id)
                   ?? throw new InvalidOperationException("Failed to retrieve created appointment.");
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AppointmentListViewModel>> GetByPatientAsync(string patientId)
    {
        var appointments = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d!.User)
            .Include(a => a.TimeSlot)
            .Include(a => a.Clinic)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return _mapper.Map<IEnumerable<AppointmentListViewModel>>(appointments);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AppointmentListViewModel>> GetByDoctorAsync(int doctorProfileId)
    {
        var appointments = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d!.User)
            .Include(a => a.TimeSlot)
            .Include(a => a.Clinic)
            .Where(a => a.DoctorProfileId == doctorProfileId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

        return _mapper.Map<IEnumerable<AppointmentListViewModel>>(appointments);
    }

    /// <inheritdoc />
    public async Task<AppointmentDetailViewModel?> GetByIdAsync(int id)
    {
        var appointment = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d!.User)
            .Include(a => a.TimeSlot)
            .Include(a => a.Clinic)
            .Include(a => a.Payment)
            .Include(a => a.MedicalRecords)
            .Include(a => a.Prescriptions)
            .FirstOrDefaultAsync(a => a.Id == id);

        return appointment == null ? null : _mapper.Map<AppointmentDetailViewModel>(appointment);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateStatusAsync(int id, AppointmentStatus status)
    {
        var appointment = await _unitOfWork.Repository<Appointment>()
            .Query()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (appointment == null) return false;

        var oldStatus = appointment.Status;
        appointment.Status = status;

        if (status == AppointmentStatus.Completed)
            appointment.CompletedAt = DateTime.UtcNow;

        try
        {
            await _unitOfWork.Repository<Appointment>().UpdateAsync(appointment);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Appointment {AppointmentId} status changed: {OldStatus} → {NewStatus}",
                id, oldStatus, status);

            return true;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex, "Concurrency conflict updating appointment {AppointmentId} status", id);
            return false;
        }
    }

    /// <inheritdoc />
    public async Task<bool> CancelAppointmentAsync(int id, string userId)
    {
        var appointment = await _unitOfWork.Repository<Appointment>()
            .Query()
            .FirstOrDefaultAsync(a => a.Id == id && a.PatientId == userId);

        if (appointment == null) return false;

        // Can only cancel if Pending or Confirmed
        if (appointment.Status != AppointmentStatus.Pending &&
            appointment.Status != AppointmentStatus.Confirmed)
        {
            _logger.LogWarning("Cannot cancel appointment {AppointmentId} with status {Status}",
                id, appointment.Status);
            return false;
        }

        appointment.Status = AppointmentStatus.Cancelled;

        await _unitOfWork.Repository<Appointment>().UpdateAsync(appointment);

        // Release the slot
        await _slotService.ReleaseSlotAsync(appointment.TimeSlotId);

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation("Appointment {AppointmentId} cancelled by user {UserId}", id, userId);

        return true;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AppointmentListViewModel>> GetTodayAppointmentsAsync(int? clinicId = null)
    {
        var today = DateTime.UtcNow.Date;

        var query = _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d!.User)
            .Include(a => a.TimeSlot)
            .Include(a => a.Clinic)
            .Where(a => a.TimeSlot != null && a.TimeSlot.SlotDateTime.Date == today);

        if (clinicId.HasValue)
            query = query.Where(a => a.ClinicId == clinicId.Value);

        var appointments = await query
            .OrderBy(a => a.TimeSlot!.SlotDateTime)
            .ToListAsync();

        return _mapper.Map<IEnumerable<AppointmentListViewModel>>(appointments);
    }

    /// <inheritdoc />
    public async Task<IEnumerable<AppointmentListViewModel>> GetAllAsync(int page, int pageSize)
    {
        var appointments = await _unitOfWork.Repository<Appointment>()
            .Query()
            .Include(a => a.Patient)
            .Include(a => a.Doctor).ThenInclude(d => d!.User)
            .Include(a => a.TimeSlot)
            .Include(a => a.Clinic)
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return _mapper.Map<IEnumerable<AppointmentListViewModel>>(appointments);
    }

    /// <inheritdoc />
    public async Task<int> GetTotalCountAsync()
    {
        return await _unitOfWork.Repository<Appointment>()
            .Query()
            .CountAsync();
    }

    private static string GetStatusDisplayText(AppointmentStatus status)
    {
        return status switch
        {
            AppointmentStatus.Pending => "Chờ thanh toán",
            AppointmentStatus.Confirmed => "Đã xác nhận",
            AppointmentStatus.InProgress => "Đang khám",
            AppointmentStatus.Completed => "Hoàn thành",
            AppointmentStatus.Cancelled => "Đã hủy",
            _ => status.ToString()
        };
    }
}
