using VetClinic.Core.Entities;

namespace VetClinic.Services.Interfaces;

public interface IVaccineRecordService
{
    Task<IEnumerable<VaccineRecord>> GetByPetIdAsync(int petId, string userId);
    Task<IEnumerable<VaccineRecord>> GetUpcomingAsync(int daysAhead);
    Task<VaccineRecord?> GetByIdAsync(int id, string userId);
    Task<VaccineRecord> CreateAsync(VaccineRecord vaccineRecord, string userId);
    Task UpdateAsync(VaccineRecord vaccineRecord, string userId);
}