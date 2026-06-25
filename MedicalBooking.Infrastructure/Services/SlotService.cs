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
/// Service for managing time slot reservations with optimistic concurrency control.
/// This is the core service that prevents double-booking through EF Core RowVersion.
/// </summary>
public class SlotService : ISlotService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    private readonly ILogger<SlotService> _logger;

    public SlotService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<SlotService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TimeSlotViewModel>> GetTimeSlotsAsync(int doctorProfileId, DateTime date)
    {
        var slots = await _unitOfWork.Repository<TimeSlot>()
            .Query()
            .Include(ts => ts.DoctorSchedule)
            .Where(ts => ts.DoctorSchedule.DoctorProfileId == doctorProfileId
                         && ts.DoctorSchedule.ScheduleDate.Date == date.Date
                         && ts.IsAvailable)
            .OrderBy(ts => ts.SlotDateTime)
            .ToListAsync();

        return _mapper.Map<IEnumerable<TimeSlotViewModel>>(slots);
    }

    /// <summary>
    /// Reserve a time slot using optimistic concurrency control.
    /// Uses EF Core RowVersion to detect concurrent modifications.
    /// If two patients try to book the same slot simultaneously, only one will succeed.
    /// </summary>
    public async Task<bool> ReserveSlotAsync(int slotId)
    {
        const int maxRetries = 3;
        var attempt = 0;

        while (attempt < maxRetries)
        {
            attempt++;
            try
            {
                var slot = await _unitOfWork.Repository<TimeSlot>()
                    .Query()
                    .Include(ts => ts.DoctorSchedule)
                    .FirstOrDefaultAsync(ts => ts.Id == slotId && ts.IsAvailable);

                if (slot == null)
                {
                    _logger.LogWarning("Slot {SlotId} not found or inactive", slotId);
                    return false;
                }

                if (slot.MaxPatients - slot.CurrentPatients <= 0)
                {
                    _logger.LogWarning("Slot {SlotId} is fully booked. Available: {Available}, Reserved: {Reserved}",
                        slotId, slot.MaxPatients - slot.CurrentPatients, slot.CurrentPatients);
                    return false;
                }

                // Decrement available, increment reserved
                slot.CurrentPatients++;

                await _unitOfWork.Repository<TimeSlot>().UpdateAsync(slot);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation(
                    "Slot {SlotId} reserved successfully. Available: {Available}, Reserved: {Reserved}",
                    slotId, slot.MaxPatients - slot.CurrentPatients, slot.CurrentPatients);

                return true;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogWarning(
                    "Concurrency conflict on slot {SlotId}, attempt {Attempt}/{MaxRetries}. Another user may have booked this slot.",
                    slotId, attempt, maxRetries);

                if (attempt >= maxRetries)
                {
                    _logger.LogError(ex,
                        "Failed to reserve slot {SlotId} after {MaxRetries} attempts due to concurrency conflicts.",
                        slotId, maxRetries);
                    return false;
                }

                // Wait briefly before retrying
                await Task.Delay(TimeSpan.FromMilliseconds(100 * attempt));
            }
        }

        return false;
    }

    /// <summary>
    /// Release a previously reserved time slot (e.g., on cancellation).
    /// Also uses optimistic concurrency control.
    /// </summary>
    public async Task<bool> ReleaseSlotAsync(int slotId)
    {
        try
        {
            var slot = await _unitOfWork.Repository<TimeSlot>()
                .Query()
                .Include(ts => ts.DoctorSchedule)
                .FirstOrDefaultAsync(ts => ts.Id == slotId);

            if (slot == null)
            {
                _logger.LogWarning("Cannot release slot {SlotId}: not found", slotId);
                return false;
            }

            if (slot.CurrentPatients <= 0)
            {
                _logger.LogWarning("Cannot release slot {SlotId}: no reservations to release", slotId);
                return false;
            }

            slot.CurrentPatients--;

            await _unitOfWork.Repository<TimeSlot>().UpdateAsync(slot);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Slot {SlotId} released. Available: {Available}, Reserved: {Reserved}",
                slotId, slot.MaxPatients - slot.CurrentPatients, slot.CurrentPatients);

            return true;
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogError(ex, "Concurrency conflict while releasing slot {SlotId}", slotId);
            return false;
        }
    }

    /// <summary>
    /// Generate time slots from a doctor's schedule definition.
    /// Creates individual TimeSlot records based on the schedule's time range and slot duration.
    /// </summary>
    public async Task GenerateTimeSlotsAsync(int doctorScheduleId)
    {
        var schedule = await _unitOfWork.Repository<DoctorSchedule>()
            .Query()
            .Include(ds => ds.TimeSlots)
            .FirstOrDefaultAsync(ds => ds.Id == doctorScheduleId);

        if (schedule == null)
        {
            _logger.LogWarning("Schedule {ScheduleId} not found", doctorScheduleId);
            return;
        }

        // Remove existing slots if any (only if not reserved)
        var existingSlots = schedule.TimeSlots?.Where(ts => ts.CurrentPatients == 0).ToList();
        if (existingSlots != null)
        {
            foreach (var slot in existingSlots)
            {
                await _unitOfWork.Repository<TimeSlot>().DeleteAsync(slot);
            }
        }

        // Generate new slots
        var currentTime = schedule.StartTime;
        var slotDuration = TimeSpan.FromMinutes(schedule.SlotDurationMinutes);

        while (currentTime + slotDuration <= schedule.EndTime)
        {
            var slotDateTime = schedule.ScheduleDate.Date.Add(currentTime);

            // Don't create slots in the past
            if (slotDateTime > DateTime.UtcNow)
            {
                var timeSlot = new TimeSlot
                {
                    DoctorScheduleId = doctorScheduleId,
                    SlotDateTime = slotDateTime,
                    DurationMinutes = schedule.SlotDurationMinutes,
                    MaxPatients = 1,
                    CurrentPatients = 0,
                    IsAvailable = true
                };

                await _unitOfWork.Repository<TimeSlot>().AddAsync(timeSlot);
            }

            currentTime += slotDuration;
        }

        await _unitOfWork.SaveChangesAsync();

        _logger.LogInformation(
            "Generated time slots for schedule {ScheduleId} on {Date} from {Start} to {End}, duration {Duration}min",
            doctorScheduleId, schedule.ScheduleDate.ToString("yyyy-MM-dd"),
            schedule.StartTime, schedule.EndTime, schedule.SlotDurationMinutes);
    }
}
