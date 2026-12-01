using VetClinic.Core.Entities;

namespace VetClinic.Core.Interfaces.Repositories;

public interface IServiceRepository
{
    Task<IEnumerable<Service>> GetAllAsync();
    Task<IEnumerable<Service>> GetAllActiveAsync();
    Task<IEnumerable<Service>> GetByVeterinarianIdAsync(int veterinarianId);
    Task<Service?> GetByIdAsync(int id);
    Task<Service> AddAsync(Service service);
    void Update(Service service);
    void Delete(Service service);
}