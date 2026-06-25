using MedicalBooking.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalBooking.Infrastructure.Data.Configurations;

public class DiscountCodeConfiguration : IEntityTypeConfiguration<DiscountCode>
{
    public void Configure(EntityTypeBuilder<DiscountCode> builder)
    {
        builder.ToTable("DiscountCodes");

        builder.HasKey(dc => dc.Id);

        builder.Property(dc => dc.Code)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(dc => dc.Code)
            .IsUnique();

        builder.Property(dc => dc.DiscountPercent)
            .HasColumnType("decimal(5,2)");

        builder.Property(dc => dc.DiscountAmount)
            .HasColumnType("decimal(18,2)");
    }
}
