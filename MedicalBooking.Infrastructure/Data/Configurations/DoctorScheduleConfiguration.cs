using MedicalBooking.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalBooking.Infrastructure.Data.Configurations;

public class DoctorScheduleConfiguration : IEntityTypeConfiguration<DoctorSchedule>
{
    public void Configure(EntityTypeBuilder<DoctorSchedule> builder)
    {
        builder.ToTable("DoctorSchedules");

        builder.HasKey(ds => ds.Id);

        builder.Property(ds => ds.RowVersion)
            .IsRowVersion();

        builder.HasOne(ds => ds.DoctorProfile)
            .WithMany(dp => dp.DoctorSchedules)
            .HasForeignKey(ds => ds.DoctorProfileId)
            .OnDelete(DeleteBehavior.Cascade);
            
        builder.HasIndex(ds => new { ds.DoctorProfileId, ds.ScheduleDate })
            .IsUnique();
    }
}
