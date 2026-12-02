using VetClinic.Core.Entities;

namespace VetClinic.Services.Interfaces;

public interface IWorkingHoursService
{
    Task<IEnumerable<WorkingHours>> GetByVeterinarianIdAsync(int veterinarianId);
    Task<WorkingHours?> GetByIdAsync(int id);
    Task<WorkingHours> CreateAsync(WorkingHours workingHours);
    Task UpdateAsync(WorkingHours workingHours);
    Task DeleteAsync(int id);
}