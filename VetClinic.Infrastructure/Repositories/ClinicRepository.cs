using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Infrastructure.Repositories;

public class ClinicRepository : IClinicRepository
{
    private readonly VetClinicDbContext _context;

    public ClinicRepository(VetClinicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Clinic>> GetAllAsync()
        => await _context.Clinics.ToListAsync();

    public async Task<IEnumerable<Clinic>> GetAllActiveAsync()
        => await _context.Clinics.Where(c => c.IsActive).ToListAsync();

    public async Task<Clinic?> GetByIdAsync(int id)
        => await _context.Clinics.FindAsync(id);

    public async Task<Clinic> AddAsync(Clinic clinic)
    {
        await _context.Clinics.AddAsync(clinic);
        return clinic;
    }

    public void Update(Clinic clinic)
        => _context.Clinics.Update(clinic);

    public void Delete(Clinic clinic)
        => clinic.IsActive = false;
}