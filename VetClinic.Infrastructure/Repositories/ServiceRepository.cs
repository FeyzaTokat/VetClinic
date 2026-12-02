using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Infrastructure.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly VetClinicDbContext _context;

    public ServiceRepository(VetClinicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Service>> GetAllAsync()
        => await _context.Services.ToListAsync();

    public async Task<IEnumerable<Service>> GetAllActiveAsync()
        => await _context.Services.Where(s => s.IsActive).ToListAsync();

    public async Task<IEnumerable<Service>> GetByVeterinarianIdAsync(int veterinarianId)
        => await _context.VeterinarianServices
            .Where(vs =>
                vs.VeterinarianId == veterinarianId &&
                vs.IsActive &&
                vs.Service.IsActive)
            .Select(vs => vs.Service)
            .ToListAsync();

    public async Task<Service?> GetByIdAsync(int id)
        => await _context.Services.FindAsync(id);

    public async Task<Service> AddAsync(Service service)
    {
        await _context.Services.AddAsync(service);
        return service;
    }

    public void Update(Service service)
        => _context.Services.Update(service);

    public void Delete(Service service)
        => service.IsActive = false;
}