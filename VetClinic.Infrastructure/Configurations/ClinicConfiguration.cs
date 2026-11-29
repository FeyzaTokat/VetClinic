using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Core.Entities;

namespace VetClinic.Infrastructure.Configurations;

public class ClinicConfiguration : IEntityTypeConfiguration<Clinic>
{
    public void Configure(EntityTypeBuilder<Clinic> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.Address)
            .IsRequired()
            .HasMaxLength(250);

        builder.Property(c => c.Phone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.Email)
            .HasMaxLength(100);

        // Kliniğin açık olduğu birden fazla gün, [Flags] enum yapısı sayesinde tek bir sayısal alanda saklanır.
        builder.Property(c => c.WorkingDays)
            .HasConversion<int>();

        // Yeni klinikler varsayılan olarak aktif oluşturulur.
        builder.Property(c => c.IsActive)
            .HasDefaultValue(true);
    }
}