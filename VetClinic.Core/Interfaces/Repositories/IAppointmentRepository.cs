using VetClinic.Core.Entities;
using VetClinic.Core.Enums;

namespace VetClinic.Core.Interfaces.Repositories;

public interface IAppointmentRepository
{
    Task<IEnumerable<Appointment>> GetAllAsync();
    Task<IEnumerable<Appointment>> GetByPetIdAsync(int petId);
    Task<IEnumerable<Appointment>> GetByVeterinarianIdAsync(int veterinarianId);
    Task<IEnumerable<Appointment>> GetByStatusAsync(AppointmentStatus status);
    Task<IEnumerable<Appointment>> GetByDateRangeAsync(DateTime start, DateTime end);
    Task<Appointment?> GetByIdAsync(int id);
    Task<Appointment?> GetWithDetailsAsync(int id);

    // Çakışma kontrolü: Pending ve Approved randevular dikkate alınır
    Task<bool> HasOverlappingAppointmentAsync(
        int veterinarianId,
        DateTime start,
        DateTime end,
        int? excludeAppointmentId = null);

    Task<Appointment> AddAsync(Appointment appointment);
    void Update(Appointment appointment);
    void Delete(Appointment appointment);
}