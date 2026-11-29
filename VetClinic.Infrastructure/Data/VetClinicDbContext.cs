
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Infrastructure.Configurations;

namespace VetClinic.Infrastructure.Data;

public class VetClinicDbContext : IdentityDbContext<ApplicationUser>
{
    public VetClinicDbContext(DbContextOptions<VetClinicDbContext> options)
        : base(options)
    {
    }

    // Veritabanında oluşturulacak tablolar
    public DbSet<Clinic> Clinics { get; set; } = null!;
    public DbSet<Specialization> Specializations { get; set; } = null!;
    public DbSet<Service> Services { get; set; } = null!;
    public DbSet<Veterinarian> Veterinarians { get; set; } = null!;
    public DbSet<VeterinarianSpecialization> VeterinarianSpecializations { get; set; } = null!;
    public DbSet<VeterinarianService> VeterinarianServices { get; set; } = null!;
    public DbSet<WorkingHours> WorkingHours { get; set; } = null!;
    public DbSet<Owner> Owners { get; set; } = null!;
    public DbSet<Pet> Pets { get; set; } = null!;
    public DbSet<VaccineRecord> VaccineRecords { get; set; } = null!;
    public DbSet<Appointment> Appointments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ASP.NET Core Identity tablolarının yapılandırmaları uygulanır.
        base.OnModelCreating(modelBuilder);

        // Projedeki tüm entity yapılandırmaları uygulanır.
        modelBuilder.ApplyConfiguration(new ApplicationUserConfiguration());
        modelBuilder.ApplyConfiguration(new ClinicConfiguration());
        modelBuilder.ApplyConfiguration(new SpecializationConfiguration());
        modelBuilder.ApplyConfiguration(new ServiceConfiguration());
        modelBuilder.ApplyConfiguration(new VeterinarianConfiguration());
        modelBuilder.ApplyConfiguration(new VeterinarianSpecializationConfiguration());
        modelBuilder.ApplyConfiguration(new VeterinarianServiceConfiguration());
        modelBuilder.ApplyConfiguration(new WorkingHoursConfiguration());
        modelBuilder.ApplyConfiguration(new OwnerConfiguration());
        modelBuilder.ApplyConfiguration(new PetConfiguration());
        modelBuilder.ApplyConfiguration(new VaccineRecordConfiguration());
        modelBuilder.ApplyConfiguration(new AppointmentConfiguration());
    }
}
