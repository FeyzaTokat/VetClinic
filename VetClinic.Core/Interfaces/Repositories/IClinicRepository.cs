using VetClinic.Core.Entities;

namespace VetClinic.Core.Interfaces.Repositories;

public interface IClinicRepository
{
    Task<IEnumerable<Clinic>> GetAllAsync();
    Task<IEnumerable<Clinic>> GetAllActiveAsync();
    Task<Clinic?> GetByIdAsync(int id);
    Task<Clinic> AddAsync(Clinic clinic);
    void Update(Clinic clinic);
    void Delete(Clinic clinic);
}