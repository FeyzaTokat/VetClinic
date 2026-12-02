using VetClinic.Core.Entities;
using VetClinic.Core.Enums;

namespace VetClinic.Services.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<Appointment>> GetAllAsync();
    Task<IEnumerable<Appointment>> GetByPetIdAsync(int petId, string userId);
    Task<IEnumerable<Appointment>> GetByVeterinarianIdAsync(int veterinarianId, string userId);
    Task<Appointment?> GetByIdAsync(int id, string userId);
    Task<Appointment?> GetWithDetailsAsync(int id, string userId);
    Task<Appointment> CreateAsync(Appointment appointment, string userId);
    Task UpdateStatusAsync(int id, AppointmentStatus status, string? reason, string userId);
    Task AddExaminationNoteAsync(int id, string note, string userId);
    Task<IEnumerable<DateTime>> GetAvailableSlotsAsync(int veterinarianId, int serviceId, DateOnly date);
}