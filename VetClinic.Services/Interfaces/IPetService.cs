using VetClinic.Core.Entities;

namespace VetClinic.Services.Interfaces;

public interface IPetService
{
    Task<IEnumerable<Pet>> GetByOwnerIdAsync(int ownerId);
    Task<Pet?> GetByIdAsync(int id);
    Task<Pet?> GetWithVaccinesAsync(int id);
    Task<Pet?> GetWithAppointmentsAsync(int id);
    Task<Pet> CreateAsync(Pet pet, string userId);
    Task UpdateAsync(Pet pet, string userId);
    Task DeleteAsync(int id, string userId);
}