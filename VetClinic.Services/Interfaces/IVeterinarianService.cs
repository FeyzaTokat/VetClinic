using VetClinic.Core.Entities;

namespace VetClinic.Services.Interfaces;

public interface IVeterinarianService
{
    Task<IEnumerable<Veterinarian>> GetAllAsync();
    Task<IEnumerable<Veterinarian>> GetAllActiveAsync();
    Task<IEnumerable<Veterinarian>> GetByClinicIdAsync(int clinicId);
    Task<Veterinarian?> GetByIdAsync(int id);
    Task<Veterinarian?> GetByUserIdAsync(string userId);
    Task<Veterinarian?> GetWithDetailsAsync(int id);
    Task<Veterinarian> CreateAsync(Veterinarian veterinarian, IEnumerable<int> specializationIds, IEnumerable<int> serviceIds);
    Task UpdateAsync(Veterinarian veterinarian, IEnumerable<int> specializationIds, IEnumerable<int> serviceIds);

    // Hizmet bazlı aktif veteriner listesini dış katmanlara açar.
    Task<IEnumerable<Veterinarian>> GetAllActiveByServiceIdAsync(int serviceId);
    Task DeleteAsync(int id);
}