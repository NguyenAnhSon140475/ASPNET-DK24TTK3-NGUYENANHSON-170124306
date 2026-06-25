using MedicalBooking.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalBooking.Infrastructure.Data.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.RowVersion)
            .IsRowVersion();

        builder.Property(a => a.Symptoms)
            .HasMaxLength(1000);

        builder.Property(a => a.InsuranceNumber)
            .HasMaxLength(50);

        builder.Property(a => a.InsuranceCoverage)
            .HasColumnType("decimal(5,2)");

        builder.Property(a => a.TotalFee)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(a => a.PatientPays)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(a => a.InsurancePays)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(a => a.Notes)
            .HasMaxLength(2000);

        builder.HasOne(a => a.Patient)
            .WithMany()
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.TimeSlot)
            .WithMany()
            .HasForeignKey(a => a.TimeSlotId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Clinic)
            .WithMany(c => c.Appointments)
            .HasForeignKey(a => a.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.DiscountCode)
            .WithMany(dc => dc.Appointments)
            .HasForeignKey(a => a.DiscountCodeId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
