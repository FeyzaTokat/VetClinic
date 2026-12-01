using VetClinic.Core.Entities;

namespace VetClinic.Core.Interfaces.Repositories;

public interface IOwnerRepository
{
    Task<IEnumerable<Owner>> GetAllAsync();
    Task<Owner?> GetByIdAsync(int id);
    Task<Owner?> GetByUserIdAsync(string userId);
    Task<Owner?> GetWithPetsAsync(int id);
    Task<Owner> AddAsync(Owner owner);
    void Update(Owner owner);
    void Delete(Owner owner);
}