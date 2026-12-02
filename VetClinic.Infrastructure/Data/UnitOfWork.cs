using Microsoft.EntityFrameworkCore.Storage;
using VetClinic.Core.Interfaces;
using VetClinic.Core.Interfaces.Repositories;
using VetClinic.Infrastructure.Repositories;

namespace VetClinic.Infrastructure.Data;

public class UnitOfWork : IUnitOfWork
{
    private readonly VetClinicDbContext _context;
    private IDbContextTransaction? _transaction;

    // Repository'ler
    private IClinicRepository? _clinics;
    private IOwnerRepository? _owners;
    private IVeterinarianRepository? _veterinarians;
    private IPetRepository? _pets;
    private IServiceRepository? _services;
    private ISpecializationRepository? _specializations;
    private IWorkingHoursRepository? _workingHours;
    private IAppointmentRepository? _appointments;
    private IVaccineRecordRepository? _vaccineRecords;

    public UnitOfWork(VetClinicDbContext context)
    {
        _context = context;
    }

    // Lazy initialization — sadece kullanıldığında oluşturulur
    public IClinicRepository Clinics
        => _clinics ??= new ClinicRepository(_context);

    public IOwnerRepository Owners
        => _owners ??= new OwnerRepository(_context);

    public IVeterinarianRepository Veterinarians
        => _veterinarians ??= new VeterinarianRepository(_context);

    public IPetRepository Pets
        => _pets ??= new PetRepository(_context);

    public IServiceRepository Services
        => _services ??= new ServiceRepository(_context);

    public ISpecializationRepository Specializations
        => _specializations ??= new SpecializationRepository(_context);

    public IWorkingHoursRepository WorkingHours
        => _workingHours ??= new WorkingHoursRepository(_context);

    public IAppointmentRepository Appointments
        => _appointments ??= new AppointmentRepository(_context);

    public IVaccineRecordRepository VaccineRecords
        => _vaccineRecords ??= new VaccineRecordRepository(_context);

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();

    public async Task BeginTransactionAsync()
        => _transaction = await _context.Database.BeginTransactionAsync();

    public async Task CommitAsync()
    {
        if (_transaction != null)
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _transaction = null;
    }
}