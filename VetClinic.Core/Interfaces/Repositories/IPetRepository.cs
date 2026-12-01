using VetClinic.Core.Entities;

namespace VetClinic.Core.Interfaces.Repositories;

public interface IPetRepository
{
    Task<IEnumerable<Pet>> GetAllAsync();
    Task<IEnumerable<Pet>> GetByOwnerIdAsync(int ownerId);
    Task<Pet?> GetByIdAsync(int id);
    Task<Pet?> GetByNameAndOwnerIdAsync(string name, int ownerId);
    Task<Pet?> GetWithVaccinesAsync(int id);
    Task<Pet?> GetWithAppointmentsAsync(int id);
    Task<Pet> AddAsync(Pet pet);
    void Update(Pet pet);
    void Delete(Pet pet);
}