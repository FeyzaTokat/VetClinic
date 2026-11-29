using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Core.Entities;

namespace VetClinic.Infrastructure.Configurations;

public class VeterinarianServiceConfiguration
    : IEntityTypeConfiguration<VeterinarianService>
{
    public void Configure(EntityTypeBuilder<VeterinarianService> builder)
    {
        builder.HasKey(vs => vs.Id);

        // Aynı veteriner-hizmet çifti tekrar eklenemez
        builder.HasIndex(vs => new { vs.VeterinarianId, vs.ServiceId })
            .IsUnique();

        builder.Property(vs => vs.IsActive)
            .HasDefaultValue(true);

        // Veteriner silindiğinde ona ait hizmet eşleştirmeleri de silinir.
        builder.HasOne(vs => vs.Veterinarian)
            .WithMany(v => v.VeterinarianServices)
            .HasForeignKey(vs => vs.VeterinarianId)
            .OnDelete(DeleteBehavior.Cascade);

        // Hizmet silindiğinde o hizmete ait veteriner eşleştirmeleri de silinir.
        builder.HasOne(vs => vs.Service)
            .WithMany(s => s.VeterinarianServices)
            .HasForeignKey(vs => vs.ServiceId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}