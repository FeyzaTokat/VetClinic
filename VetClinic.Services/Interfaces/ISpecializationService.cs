using VetClinic.Core.Entities;

namespace VetClinic.Services.Interfaces;

public interface ISpecializationService
{
    Task<IEnumerable<Specialization>> GetAllAsync();
    Task<IEnumerable<Specialization>> GetAllActiveAsync();
    Task<Specialization?> GetByIdAsync(int id);
    Task<Specialization> CreateAsync(Specialization specialization);
    Task UpdateAsync(Specialization specialization);
    Task DeleteAsync(int id);
}