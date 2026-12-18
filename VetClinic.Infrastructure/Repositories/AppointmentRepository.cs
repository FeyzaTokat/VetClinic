using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Core.Enums;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Data;

namespace VetClinic.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly VetClinicDbContext _context;

    public AppointmentRepository(VetClinicDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Appointment>> GetAllAsync()
        => await _context.Appointments
            .Include(a => a.Pet)
            .Include(a => a.Veterinarian).ThenInclude(v => v.User)
            .Include(a => a.Service)
            .Include(a => a.Clinic)
            .OrderByDescending(a => a.StartDateTime)
            .ToListAsync();

    public async Task<IEnumerable<Appointment>> GetByPetIdAsync(int petId)
        => await _context.Appointments
            .Where(a => a.PetId == petId)
            .Include(a => a.Veterinarian).ThenInclude(v => v.User)
            .Include(a => a.Service)
            .Include(a => a.Clinic)
            .OrderByDescending(a => a.StartDateTime)
            .ToListAsync();

    public async Task<IEnumerable<Appointment>> GetByVeterinarianIdAsync(int veterinarianId)
        => await _context.Appointments
            .Where(a => a.VeterinarianId == veterinarianId)
            .Include(a => a.Pet)
            .Include(a => a.Service)
            .Include(a => a.Clinic)
            .OrderByDescending(a => a.StartDateTime)
            .ToListAsync();

    public async Task<IEnumerable<Appointment>> GetByStatusAsync(AppointmentStatus status)
        => await _context.Appointments
            .Where(a => a.Status == status)
            .Include(a => a.Pet)
            .Include(a => a.Veterinarian).ThenInclude(v => v.User)
            .Include(a => a.Service)
            .Include(a => a.Clinic)
            .OrderByDescending(a => a.StartDateTime)
            .ToListAsync();

    public async Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime start, DateTime end)
        => await _context.Appointments
            .Where(a => a.StartDateTime < end && a.StartDateTime.AddMinutes(a.DurationMinutes) > start)
            .Include(a => a.Pet)
            .Include(a => a.Veterinarian).ThenInclude(v => v.User)
            .Include(a => a.Service)
            .Include(a => a.Clinic)
            .OrderBy(a => a.StartDateTime)
            .ToListAsync();

    public async Task<Appointment?> GetByIdAsync(int id)
        => await _context.Appointments.FindAsync(id);


    public async Task<Appointment?> GetWithDetailsAsync(int id)
        => await _context.Appointments
            .Include(a => a.Pet)
                .ThenInclude(p => p.Owner)
                    .ThenInclude(o => o.User)
            .Include(a => a.Pet)
                .ThenInclude(p => p.VaccineRecords)
            .Include(a => a.Veterinarian)
                .ThenInclude(v => v.User)
            .Include(a => a.Service)
            .Include(a => a.Clinic)
            .FirstOrDefaultAsync(a => a.Id == id);


    public async Task<bool> HasOverlappingAppointmentAsync(
        int veterinarianId,
        DateTime start,
        DateTime end,
        int? excludeAppointmentId = null)
    {
        // Sadece Pending ve Approved randevular çakışma sayılır
        var query = _context.Appointments
            .Where(a => a.VeterinarianId == veterinarianId
                && (a.Status == AppointmentStatus.Pending ||
                    a.Status == AppointmentStatus.Approved)
                && a.StartDateTime < end
                && a.StartDateTime.AddMinutes(a.DurationMinutes) > start);

        if (excludeAppointmentId.HasValue)
            query = query.Where(a => a.Id != excludeAppointmentId.Value);

        return await query.AnyAsync();
    }

    public async Task<Appointment> AddAsync(Appointment appointment)
    {
        await _context.Appointments.AddAsync(appointment);
        return appointment;
    }

    public void Update(Appointment appointment)
        => _context.Appointments.Update(appointment);

    public void Delete(Appointment appointment)
        => _context.Appointments.Remove(appointment);
}