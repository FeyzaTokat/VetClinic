using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Infrastructure.Repositories;

public class VeterinarianRepository : IVeterinarianRepository
{
    private readonly VetClinicDbContext _context;

    public VeterinarianRepository(VetClinicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Veterinarian>> GetAllAsync()
        => await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.Clinic)
            .ToListAsync();

    public async Task<IEnumerable<Veterinarian>> GetAllActiveAsync()
        => await _context.Veterinarians
            .Where(v => v.IsActive)
            .Include(v => v.User)
            .Include(v => v.Clinic)
            .Include(v => v.VeterinarianSpecializations)
                .ThenInclude(vs => vs.Specialization)
            .Include(v => v.VeterinarianServices)
            .ThenInclude(vs => vs.Service)
            .ToListAsync();

    public async Task<IEnumerable<Veterinarian>> GetByClinicIdAsync(int clinicId)
        => await _context.Veterinarians
            .Where(v => v.ClinicId == clinicId && v.IsActive)
            .Include(v => v.User)
            .Include(v => v.Clinic)
            .ToListAsync();

    public async Task<Veterinarian?> GetByIdAsync(int id)
        => await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.Clinic)
            .FirstOrDefaultAsync(v => v.Id == id);

    public async Task<Veterinarian?> GetByUserIdAsync(string userId)
        => await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.Clinic)
            .FirstOrDefaultAsync(v => v.UserId == userId);

    public async Task<Veterinarian?> GetWithDetailsAsync(int id)
        => await _context.Veterinarians
            .Include(v => v.User)
            .Include(v => v.Clinic)
            .Include(v => v.VeterinarianSpecializations)
                .ThenInclude(vs => vs.Specialization)
            .Include(v => v.VeterinarianServices)
                .ThenInclude(vs => vs.Service)
            .Include(v => v.WorkingHours.Where(w => w.IsActive))
            .FirstOrDefaultAsync(v => v.Id == id);

    public async Task<Veterinarian> AddAsync(Veterinarian veterinarian)
    {
        await _context.Veterinarians.AddAsync(veterinarian);
        return veterinarian;
    }

    public void Update(Veterinarian veterinarian)
        => _context.Veterinarians.Update(veterinarian);

    public void Delete(Veterinarian veterinarian)
        => veterinarian.IsActive = false;

    public async Task UpdateSpecializationsAsync(int veterinarianId, IEnumerable<int> specializationIds)
    {
        // Mevcut uzmanlıkları sil
        var existing = await _context.VeterinarianSpecializations
            .Where(vs => vs.VeterinarianId == veterinarianId)
            .ToListAsync();
        _context.VeterinarianSpecializations.RemoveRange(existing);

        // Yenilerini ekle
        var newSpecializations = specializationIds.Select(sid => new VeterinarianSpecialization
        {
            VeterinarianId = veterinarianId,
            SpecializationId = sid
        });
        await _context.VeterinarianSpecializations.AddRangeAsync(newSpecializations);
    }
    public async Task<IEnumerable<Veterinarian>> GetAllActiveByServiceIdAsync(int serviceId)
    {
        // Join tablosu üzerinden SQL tarafında filtreler; N+1 hizmet sorgusunu önler.
        return await _context.Veterinarians
            .AsNoTracking()
            .Include(v => v.User)
            .Include(v => v.Clinic)
            .Where(v => v.IsActive &&
                        v.VeterinarianServices.Any(vs => vs.ServiceId == serviceId && vs.IsActive))
            .ToListAsync();
    }
    public async Task UpdateServicesAsync(int veterinarianId, IEnumerable<int> serviceIds)
    {
        // Mevcut hizmetleri sil
        var existing = await _context.VeterinarianServices
            .Where(vs => vs.VeterinarianId == veterinarianId)
            .ToListAsync();
        _context.VeterinarianServices.RemoveRange(existing);

        // Yenilerini ekle
        var newServices = serviceIds.Select(sid => new VeterinarianService
        {
            VeterinarianId = veterinarianId,
            ServiceId = sid,
            IsActive = true
        });
        await _context.VeterinarianServices.AddRangeAsync(newServices);
    }
}