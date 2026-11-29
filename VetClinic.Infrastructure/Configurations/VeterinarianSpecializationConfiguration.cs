using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Core.Entities;

namespace VetClinic.Infrastructure.Configurations;

public class VeterinarianSpecializationConfiguration
    : IEntityTypeConfiguration<VeterinarianSpecialization>
{
    public void Configure(EntityTypeBuilder<VeterinarianSpecialization> builder)
    {   
        // Veteriner ve uzmanlık alanı birlikte primary key'i oluşturur.
        builder.HasKey(vs => new { vs.VeterinarianId, vs.SpecializationId });

        // VeterinarianSpecialization → Veterinarian (N:1)
        // Veteriner silindiğinde ilişkili uzmanlık eşleştirmeleri de silinir.
        builder.HasOne(vs => vs.Veterinarian)
            .WithMany(v => v.VeterinarianSpecializations)
            .HasForeignKey(vs => vs.VeterinarianId)
            .OnDelete(DeleteBehavior.Cascade);

        // VeterinarianSpecialization → Specialization (N:1)
        // Uzmanlık alanı silindiğinde ilişkili veteriner eşleştirmeleri de silinir.
        builder.HasOne(vs => vs.Specialization)
            .WithMany(s => s.VeterinarianSpecializations)
            .HasForeignKey(vs => vs.SpecializationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}