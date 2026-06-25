using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// Doctor profile containing professional information, fees, and verification status.
/// </summary>
public class DoctorProfile
{
    /// <summary>
    /// Primary key.
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Foreign key to the Identity user.
    /// </summary>
    [Required]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Medical specialization (e.g., Tim mạch, Nhi khoa).
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Specialization { get; set; } = string.Empty;

    /// <summary>
    /// Medical license number.
    /// </summary>
    [Required]
    [MaxLength(50)]
    public string LicenseNumber { get; set; } = string.Empty;

    /// <summary>
    /// Years of professional experience.
    /// </summary>
    public int YearsOfExperience { get; set; }

    /// <summary>
    /// Professional biography/description.
    /// </summary>
    [MaxLength(2000)]
    public string? Biography { get; set; }

    /// <summary>
    /// Education background and qualifications.
    /// </summary>
    [MaxLength(1000)]
    public string? Education { get; set; }

    /// <summary>
    /// URL to certificate/license images (JSON array or comma-separated).
    /// </summary>
    [MaxLength(2000)]
    public string? CertificateUrls { get; set; }

    /// <summary>
    /// URL to the doctor's profile/avatar image.
    /// </summary>
    [MaxLength(500)]
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// Comma-separated list of diseases or symptoms treated by the doctor.
    /// </summary>
    [MaxLength(2000)]
    public string? TreatedDiseases { get; set; }

    /// <summary>
    /// Fixed consultation fee per visit.
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal ConsultationFee { get; set; }

    /// <summary>
    /// Consultation fee per additional minute (for extended consultations).
    /// </summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal ConsultationFeePerMinute { get; set; }

    /// <summary>
    /// Whether the doctor's profile has been verified by admin.
    /// </summary>
    public bool IsVerified { get; set; }

    /// <summary>
    /// Whether the doctor profile is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Average rating calculated from reviews (0-5).
    /// </summary>
    public double AverageRating { get; set; }

    /// <summary>
    /// Total number of reviews received.
    /// </summary>
    public int TotalReviews { get; set; }

    /// <summary>
    /// Date/time the profile was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date/time the profile was last updated (UTC).
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties

    /// <summary>
    /// The user associated with this doctor profile.
    /// </summary>
    [ForeignKey(nameof(UserId))]
    public virtual ApplicationUser User { get; set; } = null!;

    /// <summary>
    /// Clinics where this doctor practices.
    /// </summary>
    public virtual ICollection<DoctorClinic> DoctorClinics { get; set; } = new List<DoctorClinic>();

    /// <summary>
    /// Work schedules for this doctor.
    /// </summary>
    public virtual ICollection<DoctorSchedule> DoctorSchedules { get; set; } = new List<DoctorSchedule>();

    /// <summary>
    /// Appointments assigned to this doctor.
    /// </summary>
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    /// <summary>
    /// Reviews received by this doctor.
    /// </summary>
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
}
