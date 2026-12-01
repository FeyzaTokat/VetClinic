using VetClinic.Core.Entities;

namespace VetClinic.Core.Interfaces.Repositories;

public interface IVaccineRecordRepository
{
    Task<IEnumerable<VaccineRecord>> GetAllAsync();
    Task<IEnumerable<VaccineRecord>> GetByPetIdAsync(int petId);
    Task<IEnumerable<VaccineRecord>> GetUpcomingAsync(int daysAhead);
    Task<VaccineRecord?> GetByIdAsync(int id);
    Task<VaccineRecord> AddAsync(VaccineRecord vaccineRecord);
    void Update(VaccineRecord vaccineRecord);
    void Delete(VaccineRecord vaccineRecord);
}