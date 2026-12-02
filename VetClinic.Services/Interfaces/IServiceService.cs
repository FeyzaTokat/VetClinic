using VetClinic.Core.Entities;

namespace VetClinic.Services.Interfaces;

public interface IServiceService
{
    Task<IEnumerable<Service>> GetAllAsync();
    Task<IEnumerable<Service>> GetAllActiveAsync();
    Task<IEnumerable<Service>> GetByVeterinarianIdAsync(int veterinarianId);
    Task<Service?> GetByIdAsync(int id);
    Task<Service> CreateAsync(Service service);
    Task UpdateAsync(Service service);
    Task DeleteAsync(int id);
}