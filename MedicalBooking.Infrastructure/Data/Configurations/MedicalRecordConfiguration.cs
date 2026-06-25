using MedicalBooking.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalBooking.Infrastructure.Data.Configurations;

public class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        builder.ToTable("MedicalRecords");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Diagnosis)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(m => m.Examination)
            .HasMaxLength(2000);

        builder.Property(m => m.LabResults)
            .HasMaxLength(2000);

        builder.Property(m => m.Recommendations)
            .HasMaxLength(2000);

        builder.HasOne(m => m.Appointment)
            .WithMany(a => a.MedicalRecords)
            .HasForeignKey(m => m.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
