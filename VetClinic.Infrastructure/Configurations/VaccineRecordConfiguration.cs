using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Core.Entities;

namespace VetClinic.Infrastructure.Configurations;

public class VaccineRecordConfiguration : IEntityTypeConfiguration<VaccineRecord>
{
    public void Configure(EntityTypeBuilder<VaccineRecord> builder)
    {
        builder.HasKey(v => v.Id);

        builder.Property(v => v.VaccineName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(v => v.Notes)
            .HasMaxLength(500);

        // VaccineRecord → Pet (N:1)
        // Bir hayvana ait aşı kayıtları, hayvan kaydı silindiğinde ilişkili kayıtlarla birlikte silinir.
        builder.HasOne(v => v.Pet)
            .WithMany(p => p.VaccineRecords)
            .HasForeignKey(v => v.PetId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}