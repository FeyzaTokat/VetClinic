using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Core.Entities;

namespace VetClinic.Infrastructure.Configurations;

public class VeterinarianConfiguration : IEntityTypeConfiguration<Veterinarian>
{
    public void Configure(EntityTypeBuilder<Veterinarian> builder)
    {
        builder.HasKey(v => v.Id);

        // Her kullanıcı yalnızca bir veteriner profiline sahip olabilir.
        builder.HasIndex(v => v.UserId)
            .IsUnique();

        builder.Property(v => v.Bio)
            .HasMaxLength(500);

        builder.Property(v => v.IsActive)
            .HasDefaultValue(true);

        // Veterinarian → ApplicationUser (1:1)
        // Kullanıcı hesabının silinmesiyle veteriner kaydının da silinmesini önlemek için silme işlemi kısıtlanır.
        builder.HasOne(v => v.User)
            .WithOne(u => u.Veterinarian)
            .HasForeignKey<Veterinarian>(v => v.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Veterinarian → Clinic (N:1)
        // Kliniğin silinmesiyle ilişkili veteriner kayıtlarının kaybolmasını önlemek için silme işlemi kısıtlanır.
        builder.HasOne(v => v.Clinic)
            .WithMany(c => c.Veterinarians)
            .HasForeignKey(v => v.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}