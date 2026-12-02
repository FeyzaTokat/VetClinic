using VetClinic.Core.Entities;

namespace VetClinic.Services.Interfaces;

public interface IClinicService
{
    Task<IEnumerable<Clinic>> GetAllAsync();
    Task<IEnumerable<Clinic>> GetAllActiveAsync();
    Task<Clinic?> GetByIdAsync(int id);
    Task<Clinic> CreateAsync(Clinic clinic);
    Task UpdateAsync(Clinic clinic);
    Task DeleteAsync(int id);
}