using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Infrastructure.Repositories;

public class OwnerRepository : IOwnerRepository
{
    private readonly VetClinicDbContext _context;

    public OwnerRepository(VetClinicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Owner>> GetAllAsync()
        => await _context.Owners.Include(o => o.User).ToListAsync();

    public async Task<Owner?> GetByIdAsync(int id)
        => await _context.Owners.Include(o => o.User).FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Owner?> GetByUserIdAsync(string userId)
        => await _context.Owners.Include(o => o.User).FirstOrDefaultAsync(o => o.UserId == userId);

    public async Task<Owner?> GetWithPetsAsync(int id)
        => await _context.Owners
            .Include(o => o.User)
            .Include(o => o.Pets.Where(p => p.IsActive))
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<Owner> AddAsync(Owner owner)
    {
        await _context.Owners.AddAsync(owner);
        return owner;
    }

    public void Update(Owner owner)
        => _context.Owners.Update(owner);

    public void Delete(Owner owner)
        => _context.Owners.Remove(owner);
}