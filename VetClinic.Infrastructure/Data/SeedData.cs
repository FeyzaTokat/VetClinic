using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using VetClinic.Core.Entities;
using VetClinic.Core.Enums;

namespace VetClinic.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(
        VetClinicDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        IConfiguration configuration)
    {
        await SeedRolesAsync(roleManager);
        await SeedClinicsAsync(context);
        await SeedSpecializationsAsync(context);
        await SeedServicesAsync(context);
        await SeedAdminAsync(userManager, configuration);
        await SeedVeterinariansAsync(userManager, context, configuration);
        await SeedTestMemberAsync(userManager, context, configuration);
    }

    private static void EnsureSucceeded(IdentityResult result, string errorPrefix)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"{errorPrefix}: {errors}");
        }
    }

    // ─── Roller ───────────────────────────────────────────────
    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        string[] roles = ["Admin", "Veterinarian", "Member"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                EnsureSucceeded(result, $"'{role}' rolü oluşturulamadı");
            }
        }
    }

    // ─── Klinikler ────────────────────────────────────────────
    private static async Task SeedClinicsAsync(VetClinicDbContext context)
    {
        if (await context.Clinics.AnyAsync()) return;

        var clinics = new List<Clinic>
        {
            new()
            {
                Name = "Sakarya Veteriner Kliniği",
                Address = "Adapazarı, Sakarya",
                Phone = "0264 111 11 11",
                Email = "sakarya@vetclinic.com",
                OpeningTime = new TimeOnly(9, 0),
                ClosingTime = new TimeOnly(18, 0),
                WorkingDays = WorkingDay.Monday | WorkingDay.Tuesday |
                              WorkingDay.Wednesday | WorkingDay.Thursday |
                              WorkingDay.Friday,
                IsActive = true
            },
            new()
            {
                Name = "İstanbul Veteriner Kliniği",
                Address = "Kadıköy, İstanbul",
                Phone = "0216 222 22 22",
                Email = "istanbul@vetclinic.com",
                OpeningTime = new TimeOnly(9, 0),
                ClosingTime = new TimeOnly(18, 0),
                WorkingDays = WorkingDay.Monday | WorkingDay.Tuesday |
                              WorkingDay.Wednesday | WorkingDay.Thursday |
                              WorkingDay.Friday,
                IsActive = true
            }
        };

        await context.Clinics.AddRangeAsync(clinics);
        await context.SaveChangesAsync();
    }

    // ─── Uzmanlıklar ──────────────────────────────────────────
    private static async Task SeedSpecializationsAsync(VetClinicDbContext context)
    {
        if (await context.Specializations.AnyAsync()) return;

        var specializations = new List<Specialization>
        {
            new() { Name = "Küçük Hayvan",  IsActive = true },
            new() { Name = "Egzotik Hayvan", IsActive = true },
            new() { Name = "Cerrahi",        IsActive = true },
            new() { Name = "Dermatoloji",    IsActive = true },
            new() { Name = "Diş",            IsActive = true }
        };

        await context.Specializations.AddRangeAsync(specializations);
        await context.SaveChangesAsync();
    }

    // ─── Hizmetler ────────────────────────────────────────────
    private static async Task SeedServicesAsync(VetClinicDbContext context)
    {
        if (await context.Services.AnyAsync()) return;

        var services = new List<Service>
        {
            new() { Name = "Muayene",        Description = "Genel sağlık muayenesi",   DurationMinutes = 30, Price = 500,  IsActive = true },
            new() { Name = "Aşı",            Description = "Aşı uygulaması",           DurationMinutes = 20, Price = 300,  IsActive = true },
            new() { Name = "Kısırlaştırma",  Description = "Kısırlaştırma operasyonu", DurationMinutes = 60, Price = 1500, IsActive = true },
            new() { Name = "Diş Temizliği",  Description = "Diş taşı temizliği",       DurationMinutes = 45, Price = 800,  IsActive = true },
            new() { Name = "Tıraş & Bakım",  Description = "Tıraş ve bakım hizmeti",   DurationMinutes = 60, Price = 600,  IsActive = true }
        };

        await context.Services.AddRangeAsync(services);
        await context.SaveChangesAsync();
    }

    // ─── Admin ────────────────────────────────────────────────
    private static async Task SeedAdminAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration)
    {
        var adminEmail = configuration["SeedData:AdminEmail"]
            ?? throw new InvalidOperationException("SeedData:AdminEmail yapılandırması eksik.");

        var adminPassword = configuration["SeedData:AdminPassword"]
            ?? throw new InvalidOperationException("SeedData:AdminPassword yapılandırması eksik.");

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin != null)
        {
            if (!await userManager.IsInRoleAsync(existingAdmin, "Admin"))
                EnsureSucceeded(await userManager.AddToRoleAsync(existingAdmin, "Admin"), "Admin rolü atanamadı");
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = "Admin",
            LastName = "VetClinic",
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        EnsureSucceeded(await userManager.CreateAsync(admin, adminPassword), "Admin oluşturulamadı");
        EnsureSucceeded(await userManager.AddToRoleAsync(admin, "Admin"), "Admin rolü atanamadı");
    }

    // ─── Veterinerler ─────────────────────────────────────────
    private static async Task SeedVeterinariansAsync(
        UserManager<ApplicationUser> userManager,
        VetClinicDbContext context,
        IConfiguration configuration)
    {
        var vetPassword = configuration["SeedData:VetPassword"]
            ?? throw new InvalidOperationException("SeedData:VetPassword yapılandırması eksik.");
        var clinics = await context.Clinics.ToListAsync();
        var specializations = await context.Specializations.ToListAsync();
        var services = await context.Services.ToListAsync();

        var sakarya = clinics.First(c => c.Name.Contains("Sakarya"));
        var istanbul = clinics.First(c => c.Name.Contains("İstanbul"));

        DayOfWeek[] days =
        [
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
            DayOfWeek.Thursday, DayOfWeek.Friday
        ];

        // Dr. Ahmet Yılmaz — İstanbul
        await CreateVeterinarianAsync(
            userManager, context,
            email: "ahmet.yilmaz@vetclinic.com",
            firstName: "Ahmet", lastName: "Yılmaz",
            password: vetPassword,
            clinicId: istanbul.Id,
            bio: "Küçük hayvan ve cerrahi uzmanı",
            specializationIds:
            [
                specializations.First(s => s.Name == "Küçük Hayvan").Id,
                specializations.First(s => s.Name == "Cerrahi").Id
            ],
            serviceIds:
            [
                services.First(s => s.Name == "Muayene").Id,
                services.First(s => s.Name == "Aşı").Id,
                services.First(s => s.Name == "Kısırlaştırma").Id
            ],
            workingDays: days
        );

        // Dr. Elif Demir — Sakarya
        await CreateVeterinarianAsync(
            userManager, context,
            email: "elif.demir@vetclinic.com",
            firstName: "Elif", lastName: "Demir",
            password: vetPassword,
            clinicId: sakarya.Id,
            bio: "Egzotik hayvan ve dermatoloji uzmanı",
            specializationIds:
            [
                specializations.First(s => s.Name == "Egzotik Hayvan").Id,
                specializations.First(s => s.Name == "Dermatoloji").Id
            ],
            serviceIds:
            [
                services.First(s => s.Name == "Muayene").Id,
                services.First(s => s.Name == "Diş Temizliği").Id,
                services.First(s => s.Name == "Tıraş & Bakım").Id
            ],
            workingDays: days
        );
    }

    private static async Task CreateVeterinarianAsync(
        UserManager<ApplicationUser> userManager,
        VetClinicDbContext context,
        string email, string firstName, string lastName,
        string password, int clinicId, string bio,
        int[] specializationIds, int[] serviceIds,
        DayOfWeek[] workingDays)
    {
        if (await userManager.FindByEmailAsync(email) != null) return;

        await using var transaction = await context.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        EnsureSucceeded(await userManager.CreateAsync(user, password), $"Veteriner oluşturulamadı '{email}'");
        EnsureSucceeded(await userManager.AddToRoleAsync(user, "Veterinarian"), $"Veteriner rolü atanamadı '{email}'");

        var vet = new Veterinarian
        {
            UserId = user.Id,
            ClinicId = clinicId,
            Bio = bio,
            IsActive = true
        };
        await context.Veterinarians.AddAsync(vet);
        await context.SaveChangesAsync();

        await context.VeterinarianSpecializations.AddRangeAsync(
            specializationIds.Select(sid => new VeterinarianSpecialization
            {
                VeterinarianId = vet.Id,
                SpecializationId = sid
            })
        );

        await context.VeterinarianServices.AddRangeAsync(
            serviceIds.Select(sid => new VeterinarianService
            {
                VeterinarianId = vet.Id,
                ServiceId = sid,
                IsActive = true
            })
        );

        await context.WorkingHours.AddRangeAsync(
            workingDays.Select(day => new WorkingHours
            {
                VeterinarianId = vet.Id,
                DayOfWeek = day,
                StartTime = new TimeOnly(9, 0),
                EndTime = new TimeOnly(17, 0),
                IsActive = true
            })
        );

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    // ─── Test Üye, Evcil Hayvanlar ve Aşı Kayıtları ──────────
    private static async Task SeedTestMemberAsync(
        UserManager<ApplicationUser> userManager,
        VetClinicDbContext context,
        IConfiguration configuration)
    {
        const string memberEmail = "test@test.com";
        var memberPassword = configuration["SeedData:MemberPassword"]
            ?? throw new InvalidOperationException("SeedData:MemberPassword yapılandırması eksik.");

        if (await userManager.FindByEmailAsync(memberEmail) != null) return;

        await using var transaction = await context.Database.BeginTransactionAsync();

        var memberUser = new ApplicationUser
        {
            UserName = memberEmail,
            Email = memberEmail,
            FirstName = "Test",
            LastName = "Üye",
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        EnsureSucceeded(await userManager.CreateAsync(memberUser, memberPassword), "Test üye oluşturulamadı");
        EnsureSucceeded(await userManager.AddToRoleAsync(memberUser, "Member"), "Member rolü atanamadı");

        var owner = new Owner
        {
            UserId = memberUser.Id,
            Address = "Sakarya, Türkiye"
        };
        await context.Owners.AddAsync(owner);
        await context.SaveChangesAsync();

        var pamuk = new Pet
        {
            OwnerId = owner.Id,
            Name = "Pamuk",
            Species = "Kedi",
            Breed = "Van Kedisi",
            BirthDate = new DateOnly(2022, 3, 15),
            Weight = 4.5m,
            IsActive = true
        };

        var karabas = new Pet
        {
            OwnerId = owner.Id,
            Name = "Karabaş",
            Species = "Köpek",
            Breed = "Labrador",
            BirthDate = new DateOnly(2021, 7, 10),
            Weight = 25.0m,
            IsActive = true
        };

        await context.Pets.AddRangeAsync(pamuk, karabas);
        await context.SaveChangesAsync();

        // API ve MCP testleri için örnek aşı kayıtları
        await context.VaccineRecords.AddRangeAsync(
            new VaccineRecord
            {
                PetId = pamuk.Id,
                VaccineName = "Karma Aşı",
                AdministeredDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(-11)),
                NextDoseDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(1)),
                Notes = "Yıllık tekrar dozu planlandı."
            },
            new VaccineRecord
            {
                PetId = pamuk.Id,
                VaccineName = "Kuduz Aşısı",
                AdministeredDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(-6)),
                NextDoseDate = DateOnly.FromDateTime(DateTime.Today.AddMonths(6)),
                Notes = "Sorunsuz uygulandı."
            }
        );

        await context.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}