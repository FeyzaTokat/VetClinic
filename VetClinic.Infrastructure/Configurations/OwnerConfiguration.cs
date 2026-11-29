using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VetClinic.Core.Entities;

namespace VetClinic.Infrastructure.Configurations;

public class OwnerConfiguration : IEntityTypeConfiguration<Owner>
{
    public void Configure(EntityTypeBuilder<Owner> builder)
    {
        builder.HasKey(o => o.Id);

        // Her kullanıcının yalnızca bir owner kaydı olabilir, bu nedenle UserId alanı benzersiz olmalıdır.
        builder.HasIndex(o => o.UserId)
            .IsUnique();

        builder.Property(o => o.Address)
            .HasMaxLength(250);

        // Owner → ApplicationUser (1:1)
        // Kullanıcı hesabı silinse bile ilişkili hayvan sahibi kaydının korunması için silme işlemi kısıtlanır.
        builder.HasOne(o => o.User)
            .WithOne(u => u.Owner)
            .HasForeignKey<Owner>(o => o.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}