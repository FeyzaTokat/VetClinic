using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

// Veteriner uzmanlık alanlarını yönetir.
public class SpecializationService : ISpecializationService
{
    private readonly IUnitOfWork _unitOfWork;

    public SpecializationService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Tüm veteriner uzmanlıklarını getirir (pasif kayıtlar dahil).
    public async Task<IEnumerable<Specialization>> GetAllAsync()
        => await _unitOfWork.Specializations.GetAllAsync();

    // Yalnızca aktif veteriner uzmanlıklarını getirir.
    public async Task<IEnumerable<Specialization>> GetAllActiveAsync()
        => await _unitOfWork.Specializations.GetAllActiveAsync();

    public async Task<Specialization?> GetByIdAsync(int id)
        => await _unitOfWork.Specializations.GetByIdAsync(id);

    public async Task<Specialization> CreateAsync(Specialization specialization)
    {
        await _unitOfWork.Specializations.AddAsync(specialization);
        await _unitOfWork.SaveChangesAsync();

        return specialization;
    }

    public async Task UpdateAsync(Specialization specialization)
    {
        _unitOfWork.Specializations.Update(specialization);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var specialization = await _unitOfWork.Specializations.GetByIdAsync(id)
            ?? throw new InvalidOperationException(
                $"Uzmanlık bulunamadı: {id}");

        // Uzmanlık fiziksel olarak silinmez, pasife alınır.
        // Böylece veterinerlerle olan geçmiş ilişkileri korunur.
        _unitOfWork.Specializations.Delete(specialization);

        await _unitOfWork.SaveChangesAsync();
    }
}
