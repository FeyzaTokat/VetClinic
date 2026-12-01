using VetClinic.Core.Entities;

namespace VetClinic.Core.Interfaces.Repositories;

public interface IWorkingHoursRepository
{
    Task<IEnumerable<WorkingHours>> GetByVeterinarianIdAsync(int veterinarianId);
    Task<WorkingHours?> GetByIdAsync(int id);
    Task<WorkingHours> AddAsync(WorkingHours workingHours);
    void Update(WorkingHours workingHours);
    void Delete(WorkingHours workingHours);
}