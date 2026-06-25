using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Represents a doctor's work schedule for a specific date, including start/end times.
/// Uses RowVersion for optimistic concurrency control.
/// </summary>
public class DoctorSchedule
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Foreign key to the doctor profile.
    /// </summary>
    public int DoctorProfileId { get; set; }

    /// <summary>
    /// The date of this schedule.
    /// </summary>
    public DateTime ScheduleDate { get; set; }

    /// <summary>
    /// Start time of the work shift.
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// End time of the work shift.
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// Duration of each time slot in minutes.
    /// </summary>
    public int SlotDurationMinutes { get; set; } = 30;

    /// <summary>
    /// Whether this schedule is active and available for booking.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Notes about this schedule (e.g., special availability).
    /// </summary>
    [MaxLength(500)]
    public string? Notes { get; set; }

    /// <summary>
    /// Concurrency token for optimistic concurrency control.
    /// </summary>
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;

    /// <summary>
    /// Date/time the schedule was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date/time the schedule was last updated (UTC).
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties

    /// <summary>
    /// The doctor this schedule belongs to.
    /// </summary>
    [ForeignKey(nameof(DoctorProfileId))]
    public virtual DoctorProfile DoctorProfile { get; set; } = null!;

    /// <summary>
    /// Time slots generated from this schedule.
    /// </summary>
    public virtual ICollection<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
}
