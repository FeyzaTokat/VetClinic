using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

// Hayvan sahibi profillerini ve Identity eşleşmelerini yönetir.
public class OwnerService : IOwnerService
{
    private readonly IUnitOfWork _unitOfWork;

    public OwnerService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Tüm hayvan sahiplerini getirir.
    public async Task<IEnumerable<Owner>> GetAllAsync()
        => await _unitOfWork.Owners.GetAllAsync();

    public async Task<Owner?> GetByIdAsync(int id)
        => await _unitOfWork.Owners.GetByIdAsync(id);

    // Identity kullanıcı ID'sine bağlı hayvan sahibi profilini bulur.
    // Böylece giriş yapan kullanıcının Owner kaydına ulaşılabilir.
    public async Task<Owner?> GetByUserIdAsync(string userId)
        => await _unitOfWork.Owners.GetByUserIdAsync(userId);

    // Hayvan sahibiyle birlikte hayvanlarını da getirir.
    public async Task<Owner?> GetWithPetsAsync(int id)
        => await _unitOfWork.Owners.GetWithPetsAsync(id);

    public async Task<Owner> CreateAsync(Owner owner)
    {
        await _unitOfWork.Owners.AddAsync(owner);
        await _unitOfWork.SaveChangesAsync();

        return owner;
    }

    public async Task UpdateAsync(Owner owner)
    {
        _unitOfWork.Owners.Update(owner);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var owner = await _unitOfWork.Owners.GetByIdAsync(id)
            ?? throw new InvalidOperationException(
                $"Hayvan sahibi bulunamadı: {id}");

        // Owner entity'sinde IsActive alanı bulunmadığından
        // repository üzerinden fiziksel silme işlemi uygulanır.
        _unitOfWork.Owners.Delete(owner);

        await _unitOfWork.SaveChangesAsync();
    }
}
