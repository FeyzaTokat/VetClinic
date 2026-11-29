using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Core.Entities;

namespace VetClinic.Infrastructure.Configurations;

public class WorkingHoursConfiguration : IEntityTypeConfiguration<WorkingHours>
{
    public void Configure(EntityTypeBuilder<WorkingHours> builder)
    {
        builder.HasKey(w => w.Id);

        // Haftanın günü enum değeri veritabanında sayısal olarak saklanır.
        builder.Property(w => w.DayOfWeek)
            .HasConversion<int>();

        builder.Property(w => w.IsActive)
            .HasDefaultValue(true);

        // WorkingHours → Veterinarian (N:1)
        builder.HasOne(w => w.Veterinarian)
            .WithMany(v => v.WorkingHours)
            .HasForeignKey(w => w.VeterinarianId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}