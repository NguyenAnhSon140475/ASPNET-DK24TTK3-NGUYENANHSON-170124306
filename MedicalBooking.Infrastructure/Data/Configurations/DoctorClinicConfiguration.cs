using MedicalBooking.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalBooking.Infrastructure.Data.Configurations;

public class DoctorClinicConfiguration : IEntityTypeConfiguration<DoctorClinic>
{
    public void Configure(EntityTypeBuilder<DoctorClinic> builder)
    {
        builder.ToTable("DoctorClinics");

        builder.HasKey(dc => dc.Id);

        builder.HasOne(dc => dc.DoctorProfile)
            .WithMany(dp => dp.DoctorClinics)
            .HasForeignKey(dc => dc.DoctorProfileId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(dc => dc.Clinic)
            .WithMany(c => c.DoctorClinics)
            .HasForeignKey(dc => dc.ClinicId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(dc => new { dc.DoctorProfileId, dc.ClinicId })
            .IsUnique();
    }
}
