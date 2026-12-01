using VetClinic.Core.Entities;

namespace VetClinic.Core.Interfaces.Repositories;

public interface ISpecializationRepository
{
    Task<IEnumerable<Specialization>> GetAllAsync();
    Task<IEnumerable<Specialization>> GetAllActiveAsync();
    Task<Specialization?> GetByIdAsync(int id);
    Task<Specialization> AddAsync(Specialization specialization);
    void Update(Specialization specialization);
    void Delete(Specialization specialization);
}