using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Infrastructure.Repositories;

public class VaccineRecordRepository : IVaccineRecordRepository
{
    private readonly VetClinicDbContext _context;

    public VaccineRecordRepository(VetClinicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<VaccineRecord>> GetAllAsync()
        => await _context.VaccineRecords
            .Include(v => v.Pet)
            .ToListAsync();

    public async Task<IEnumerable<VaccineRecord>> GetByPetIdAsync(int petId)
        => await _context.VaccineRecords
            .Where(v => v.PetId == petId)
            .OrderByDescending(v => v.AdministeredDate)
            .ToListAsync();

    public async Task<IEnumerable<VaccineRecord>> GetUpcomingAsync(int daysAhead)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var future = DateOnly.FromDateTime(DateTime.Today.AddDays(daysAhead));

        return await _context.VaccineRecords
            .Where(v => v.NextDoseDate >= today && v.NextDoseDate <= future)
            .Include(v => v.Pet)
            .OrderBy(v => v.NextDoseDate)
            .ToListAsync();
    }

    public async Task<VaccineRecord?> GetByIdAsync(int id)
        => await _context.VaccineRecords
            .Include(v => v.Pet)
            .FirstOrDefaultAsync(v => v.Id == id);

    public async Task<VaccineRecord> AddAsync(VaccineRecord vaccineRecord)
    {
        await _context.VaccineRecords.AddAsync(vaccineRecord);
        return vaccineRecord;
    }

    public void Update(VaccineRecord vaccineRecord)
        => _context.VaccineRecords.Update(vaccineRecord);

    public void Delete(VaccineRecord vaccineRecord)
        => _context.VaccineRecords.Remove(vaccineRecord);
}