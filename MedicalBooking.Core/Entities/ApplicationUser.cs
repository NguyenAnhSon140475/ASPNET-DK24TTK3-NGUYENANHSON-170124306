using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MedicalBooking.Core.Entities;

/// <summary>
/// User entity extending IdentityUser with application-specific properties.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Full name of the user.
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Home address of the user.
    /// </summary>
    [MaxLength(500)]
    public string? Address { get; set; }

    /// <summary>
    /// Date of birth.
    /// </summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>
    /// Gender: true = Male, false = Female, null = Other.
    /// </summary>
    public bool? Gender { get; set; }

    /// <summary>
    /// URL to the user's avatar image.
    /// </summary>
    [MaxLength(500)]
    public string? AvatarUrl { get; set; }

    /// <summary>
    /// Health insurance number (BHYT).
    /// </summary>
    [MaxLength(20)]
    public string? InsuranceNumber { get; set; }

    /// <summary>
    /// Whether the user account is active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Date/time the account was created (UTC).
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Date/time the account was last updated (UTC).
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties

    /// <summary>
    /// Doctor profile, if the user is a doctor.
    /// </summary>
    public virtual DoctorProfile? DoctorProfile { get; set; }

    /// <summary>
    /// Appointments booked by this user as a patient.
    /// </summary>
    public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

    /// <summary>
    /// Reviews written by this user.
    /// </summary>
    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    /// <summary>
    /// Notifications for this user.
    /// </summary>
    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
