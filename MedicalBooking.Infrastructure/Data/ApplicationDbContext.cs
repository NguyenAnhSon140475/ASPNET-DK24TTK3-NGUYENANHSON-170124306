using MedicalBooking.Core.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace MedicalBooking.Infrastructure.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<DoctorProfile> DoctorProfiles { get; set; } = null!;
    public DbSet<Clinic> Clinics { get; set; } = null!;
    public DbSet<DoctorClinic> DoctorClinics { get; set; } = null!;
    public DbSet<DoctorSchedule> DoctorSchedules { get; set; } = null!;
    public DbSet<TimeSlot> TimeSlots { get; set; } = null!;
    public DbSet<Appointment> Appointments { get; set; } = null!;
    public DbSet<Payment> Payments { get; set; } = null!;
    public DbSet<MedicalRecord> MedicalRecords { get; set; } = null!;
    public DbSet<Prescription> Prescriptions { get; set; } = null!;
    public DbSet<Review> Reviews { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<DiscountCode> DiscountCodes { get; set; } = null!;
    public DbSet<Article> Articles { get; set; } = null!;
    public DbSet<SystemSetting> SystemSettings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply all configurations defined in the assembly (IEntityTypeConfiguration<T>)
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Rename AspNet identity tables for cleaner schema (optional)
        builder.Entity<ApplicationUser>(entity => { entity.ToTable(name: "Users"); });
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>(entity => { entity.ToTable(name: "Roles"); });
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>(entity => { entity.ToTable("UserRoles"); });
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>(entity => { entity.ToTable("UserClaims"); });
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>(entity => { entity.ToTable("UserLogins"); });
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>(entity => { entity.ToTable("RoleClaims"); });
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>(entity => { entity.ToTable("UserTokens"); });
    }
}
