using VetClinic.Core.Entities;
using VetClinic.Core.Enums;

namespace VetClinic.Services.Interfaces;

public interface IAppointmentService
{
    Task<IEnumerable<Appointment>> GetAllAsync();

    Task<IEnumerable<Appointment>> GetByPetIdAsync(
        int petId, string userId, string role);

    Task<IEnumerable<Appointment>> GetByVeterinarianIdAsync(
        int veterinarianId, string userId, string role);

    Task<Appointment?> GetByIdAsync(
        int id, string userId, string role);

    Task<Appointment?> GetWithDetailsAsync(
        int id, string userId, string role);

    Task<Appointment> CreateAsync(
        Appointment appointment, string userId, string role);

    Task UpdateStatusAsync(
        int id, AppointmentStatus status, string? reason,
        string userId, string role);

    Task AddExaminationNoteAsync(
        int id, string note, string userId, string role);

    Task<IEnumerable<DateTime>> GetAvailableSlotsAsync(
        int veterinarianId, int serviceId, DateOnly date);
}