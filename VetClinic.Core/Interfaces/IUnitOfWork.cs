using VetClinic.Core.Interfaces.Repositories;

namespace VetClinic.Core.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IClinicRepository Clinics { get; }
    IOwnerRepository Owners { get; }
    IVeterinarianRepository Veterinarians { get; }
    IPetRepository Pets { get; }
    IServiceRepository Services { get; }
    ISpecializationRepository Specializations { get; }
    IWorkingHoursRepository WorkingHours { get; }
    IAppointmentRepository Appointments { get; }
    IVaccineRecordRepository VaccineRecords { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}