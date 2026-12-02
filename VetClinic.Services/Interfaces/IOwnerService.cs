using VetClinic.Core.Entities;

namespace VetClinic.Services.Interfaces;

public interface IOwnerService
{
    Task<IEnumerable<Owner>> GetAllAsync();
    Task<Owner?> GetByIdAsync(int id);
    Task<Owner?> GetByUserIdAsync(string userId);
    Task<Owner?> GetWithPetsAsync(int id);
    Task<Owner> CreateAsync(Owner owner);
    Task UpdateAsync(Owner owner);
    Task DeleteAsync(int id);
}