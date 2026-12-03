using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

public class VeterinarianService : IVeterinarianService
{
    private readonly IUnitOfWork _unitOfWork;

    public VeterinarianService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Tüm veterinerleri getirir (pasif kayıtlar dahil).
    public async Task<IEnumerable<Veterinarian>> GetAllAsync()
        => await _unitOfWork.Veterinarians.GetAllAsync();

    // Yalnızca aktif veterinerleri getirir.
    public async Task<IEnumerable<Veterinarian>> GetAllActiveAsync()
        => await _unitOfWork.Veterinarians.GetAllActiveAsync();

    // Belirli bir kliniğe bağlı veterinerleri getirir.
    public async Task<IEnumerable<Veterinarian>> GetByClinicIdAsync(int clinicId)
        => await _unitOfWork.Veterinarians.GetByClinicIdAsync(clinicId);

    public async Task<Veterinarian?> GetByIdAsync(int id)
        => await _unitOfWork.Veterinarians.GetByIdAsync(id);

    // Identity kullanıcı ID'sine bağlı veteriner profilini bulur.
    public async Task<Veterinarian?> GetByUserIdAsync(string userId)
        => await _unitOfWork.Veterinarians.GetByUserIdAsync(userId);

    // Veterineri uzmanlıkları ve sunduğu hizmetlerle birlikte getirir.
    public async Task<Veterinarian?> GetWithDetailsAsync(int id)
        => await _unitOfWork.Veterinarians.GetWithDetailsAsync(id);

    public async Task<Veterinarian> CreateAsync(
        Veterinarian veterinarian,
        IEnumerable<int> specializationIds,
        IEnumerable<int> serviceIds)
    {
        // Veteriner ve uzmanlık/hizmet ilişkileri tek bir işlem
        // içerisinde tamamlanır. İşlemlerden biri başarısız olursa
        // tüm değişiklikler geri alınır.
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            await _unitOfWork.Veterinarians.AddAsync(veterinarian);

            // Veterinerin veritabanına kaydedilmesi gerekir.
            // Böylece ilişkilerde kullanılacak Veterinarian.Id değeri oluşur.
            await _unitOfWork.SaveChangesAsync();

            // Veterinerin uzmanlık ilişkileri oluşturulur.
            await _unitOfWork.Veterinarians.UpdateSpecializationsAsync(
                veterinarian.Id, specializationIds);

            // Veterinerin sunabileceği hizmet ilişkileri oluşturulur.
            await _unitOfWork.Veterinarians.UpdateServicesAsync(
                veterinarian.Id, serviceIds);

            // Veteriner ve ilişkileri veritabanına kaydedilir.
            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitAsync();

            return veterinarian;
        }
        catch
        {
            // İşlemlerden herhangi biri başarısız olursa
            // yapılan değişiklikler geri alınır.
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    public async Task UpdateAsync(
        Veterinarian veterinarian,
        IEnumerable<int> specializationIds,
        IEnumerable<int> serviceIds)
    {
        // Veteriner bilgileri ve ilişkileri birlikte güncellenir.
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            _unitOfWork.Veterinarians.Update(veterinarian);

            // Veterinerin mevcut uzmanlık ilişkileri verilen listeye göre güncellenir.
            await _unitOfWork.Veterinarians.UpdateSpecializationsAsync(
                veterinarian.Id, specializationIds);

            // Veterinerin sunduğu hizmet ilişkileri verilen listeye göre güncellenir.
            await _unitOfWork.Veterinarians.UpdateServicesAsync(
                veterinarian.Id, serviceIds);

            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitAsync();
        }
        catch
        {
            // Güncelleme sırasında hata oluşursa tüm değişiklikler geri alınır.
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    public async Task DeleteAsync(int id)
    {
        var veterinarian = await _unitOfWork.Veterinarians.GetByIdAsync(id)
            ?? throw new InvalidOperationException(
                $"Veteriner bulunamadı: {id}");

        // Veteriner fiziksel olarak silinmez; pasife alınır.
        // Böylece geçmiş randevu ve ilişkili kayıtlar korunur.
        _unitOfWork.Veterinarians.Delete(veterinarian);

        await _unitOfWork.SaveChangesAsync();
    }
}
