using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Represents a specific bookable time slot within a doctor's schedule.
/// Uses RowVersion for optimistic concurrency to prevent double-booking.
/// </summary>
public class TimeSlot
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Foreign key to the doctor schedule.
    /// </summary>
    public int DoctorScheduleId { get; set; }

    /// <summary>
    /// The exact date and time of this slot.
    /// </summary>
    public DateTime SlotDateTime { get; set; }

    /// <summary>
    /// Duration of this slot in minutes.
    /// </summary>
    public int DurationMinutes { get; set; } = 30;

    /// <summary>
    /// Whether this slot has been booked.
    /// </summary>
    public bool IsBooked { get; set; }

    /// <summary>
    /// Whether this slot is available for booking.
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// Maximum number of patients allowed in this slot.
    /// </summary>
    public int MaxPatients { get; set; } = 1;

    /// <summary>
    /// Current number of patients booked in this slot.
    /// </summary>
    public int CurrentPatients { get; set; }

    /// <summary>
    /// Concurrency token for optimistic concurrency control.
    /// </summary>
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;

    /// <summary>
    /// Date/time this slot was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties

    /// <summary>
    /// The schedule this time slot belongs to.
    /// </summary>
    [ForeignKey(nameof(DoctorScheduleId))]
    public virtual DoctorSchedule DoctorSchedule { get; set; } = null!;

    /// <summary>
    /// Appointment booked for this slot (if any).
    /// </summary>
    public virtual Appointment? Appointment { get; set; }
}
