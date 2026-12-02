using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Infrastructure.Repositories;

public class WorkingHoursRepository : IWorkingHoursRepository
{
    private readonly VetClinicDbContext _context;

    public WorkingHoursRepository(VetClinicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<WorkingHours>> GetByVeterinarianIdAsync(int veterinarianId)
        => await _context.WorkingHours
            .Where(w => w.VeterinarianId == veterinarianId && w.IsActive)
            .ToListAsync();

    public async Task<WorkingHours?> GetByIdAsync(int id)
        => await _context.WorkingHours.FindAsync(id);

    public async Task<WorkingHours> AddAsync(WorkingHours workingHours)
    {
        await _context.WorkingHours.AddAsync(workingHours);
        return workingHours;
    }

    public void Update(WorkingHours workingHours)
        => _context.WorkingHours.Update(workingHours);

    public void Delete(WorkingHours workingHours)
        => workingHours.IsActive = false;
}