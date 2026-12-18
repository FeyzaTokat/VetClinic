using VetClinic.Core.Entities;

namespace VetClinic.Core.Interfaces.Repositories;

public interface IVeterinarianRepository
{
    Task<IEnumerable<Veterinarian>> GetAllAsync();
    Task<IEnumerable<Veterinarian>> GetAllActiveAsync();
    Task<IEnumerable<Veterinarian>> GetByClinicIdAsync(int clinicId);
    Task<Veterinarian?> GetByIdAsync(int id);
    Task<Veterinarian?> GetByUserIdAsync(string userId);
    Task<Veterinarian?> GetWithDetailsAsync(int id);
    Task<Veterinarian> AddAsync(Veterinarian veterinarian);
    void Update(Veterinarian veterinarian);
    void Delete(Veterinarian veterinarian);
    Task UpdateSpecializationsAsync(int veterinarianId, IEnumerable<int> specializationIds);
    Task UpdateServicesAsync(int veterinarianId, IEnumerable<int> serviceIds);

    // Seçilen hizmeti sunan aktif veterinerleri tek sorguda getirir.
    Task<IEnumerable<Veterinarian>> GetAllActiveByServiceIdAsync(int serviceId);
}