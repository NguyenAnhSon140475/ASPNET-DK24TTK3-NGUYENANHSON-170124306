using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Many-to-many relationship between DoctorProfile and Clinic.
/// </summary>
public class DoctorClinic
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
    /// Foreign key to the clinic.
    /// </summary>
    public int ClinicId { get; set; }

    /// <summary>
    /// Whether this doctor-clinic link is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Date this association was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties

    /// <summary>
    /// The doctor in this relationship.
    /// </summary>
    [ForeignKey(nameof(DoctorProfileId))]
    public virtual DoctorProfile DoctorProfile { get; set; } = null!;

    /// <summary>
    /// The clinic in this relationship.
    /// </summary>
    [ForeignKey(nameof(ClinicId))]
    public virtual Clinic Clinic { get; set; } = null!;
}
