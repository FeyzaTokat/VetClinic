using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Infrastructure.Repositories;

public class SpecializationRepository : ISpecializationRepository
{
    private readonly VetClinicDbContext _context;

    public SpecializationRepository(VetClinicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Specialization>> GetAllAsync()
        => await _context.Specializations.ToListAsync();

    public async Task<IEnumerable<Specialization>> GetAllActiveAsync()
        => await _context.Specializations.Where(s => s.IsActive).ToListAsync();

    public async Task<Specialization?> GetByIdAsync(int id)
        => await _context.Specializations.FindAsync(id);

    public async Task<Specialization> AddAsync(Specialization specialization)
    {
        await _context.Specializations.AddAsync(specialization);
        return specialization;
    }

    public void Update(Specialization specialization)
        => _context.Specializations.Update(specialization);

    public void Delete(Specialization specialization)
        => specialization.IsActive = false;
}