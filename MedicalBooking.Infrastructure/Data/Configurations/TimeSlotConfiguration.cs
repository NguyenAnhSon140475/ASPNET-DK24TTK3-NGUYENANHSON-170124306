using MedicalBooking.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalBooking.Infrastructure.Data.Configurations;

public class TimeSlotConfiguration : IEntityTypeConfiguration<TimeSlot>
{
    public void Configure(EntityTypeBuilder<TimeSlot> builder)
    {
        builder.ToTable("TimeSlots");

        builder.HasKey(ts => ts.Id);

        builder.Property(ts => ts.RowVersion)
            .IsRowVersion();

        builder.HasOne(ts => ts.DoctorSchedule)
            .WithMany(ds => ds.TimeSlots)
            .HasForeignKey(ts => ts.DoctorScheduleId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(ts => new { ts.DoctorScheduleId, ts.SlotDateTime })
            .IsUnique();
    }
}
