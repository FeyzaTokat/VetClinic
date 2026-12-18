using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

// Veteriner kaydını uzmanlık ve hizmet ilişkileriyle birlikte yönetir[cite: 37].
public class VeterinarianService : IVeterinarianService
{
    private readonly IUnitOfWork _unitOfWork;

    public VeterinarianService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Tüm veterinerleri getirir (pasif kayıtlar dahil)[cite: 37].
    public async Task<IEnumerable<Veterinarian>> GetAllAsync()
        => await _unitOfWork.Veterinarians.GetAllAsync();

    // Yalnızca aktif veterinerleri getirir[cite: 37].
    public async Task<IEnumerable<Veterinarian>> GetAllActiveAsync()
        => await _unitOfWork.Veterinarians.GetAllActiveAsync();

    // Seçilen hizmeti sunan aktif veterinerleri tek sorguda getirir (N+1 önleme).
    public async Task<IEnumerable<Veterinarian>> GetAllActiveByServiceIdAsync(int serviceId)
        => await _unitOfWork.Veterinarians.GetAllActiveByServiceIdAsync(serviceId);

    // Belirli bir kliniğe bağlı veterinerleri getirir[cite: 37].
    public async Task<IEnumerable<Veterinarian>> GetByClinicIdAsync(int clinicId)
        => await _unitOfWork.Veterinarians.GetByClinicIdAsync(clinicId);

    public async Task<Veterinarian?> GetByIdAsync(int id)
        => await _unitOfWork.Veterinarians.GetByIdAsync(id);

    // Identity kullanıcı ID'sine bağlı veteriner profilini bulur[cite: 37].
    public async Task<Veterinarian?> GetByUserIdAsync(string userId)
        => await _unitOfWork.Veterinarians.GetByUserIdAsync(userId);

    // Veterineri uzmanlıkları ve sunduğu hizmetlerle birlikte getirir[cite: 37].
    public async Task<Veterinarian?> GetWithDetailsAsync(int id)
        => await _unitOfWork.Veterinarians.GetWithDetailsAsync(id);

    // Veteriner ve ilişkilerini tek transaction içinde oluşturur; hatada geri alır[cite: 37].
    public async Task<Veterinarian> CreateAsync(
        Veterinarian veterinarian,
        IEnumerable<int> specializationIds,
        IEnumerable<int> serviceIds)
    {
        // Veteriner ve uzmanlık/hizmet ilişkileri tek bir işlem
        // içerisinde tamamlanır. İşlemlerden biri başarısız olursa
        // tüm değişiklikler geri alınır[cite: 37].
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            await _unitOfWork.Veterinarians.AddAsync(veterinarian);

            // Veterinerin veritabanına kaydedilmesi gerekir.
            // Böylece ilişkilerde kullanılacak Veterinarian.Id değeri oluşur[cite: 37].
            await _unitOfWork.SaveChangesAsync();

            // Veterinerin uzmanlık ilişkileri oluşturulur[cite: 37].
            await _unitOfWork.Veterinarians.UpdateSpecializationsAsync(
                veterinarian.Id, specializationIds);

            // Veterinerin sunabileceği hizmet ilişkileri oluşturulur[cite: 37].
            await _unitOfWork.Veterinarians.UpdateServicesAsync(
                veterinarian.Id, serviceIds);

            // Veteriner ve ilişkileri veritabanına kaydedilir[cite: 37].
            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitAsync();

            return veterinarian;
        }
        catch
        {
            // İşlemlerden herhangi biri başarısız olursa
            // yapılan değişiklikler geri alınır[cite: 37].
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    // Veteriner bilgilerini ve ilişkilerini transaction içinde günceller[cite: 37].
    public async Task UpdateAsync(
        Veterinarian veterinarian,
        IEnumerable<int> specializationIds,
        IEnumerable<int> serviceIds)
    {
        // Veteriner bilgileri ve ilişkileri birlikte güncellenir[cite: 37].
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            _unitOfWork.Veterinarians.Update(veterinarian);

            // Veterinerin mevcut uzmanlık ilişkileri verilen listeye göre güncellenir[cite: 37].
            await _unitOfWork.Veterinarians.UpdateSpecializationsAsync(
                veterinarian.Id, specializationIds);

            // Veterinerin sunduğu hizmet ilişkileri verilen listeye göre güncellenir[cite: 37].
            await _unitOfWork.Veterinarians.UpdateServicesAsync(
                veterinarian.Id, serviceIds);

            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitAsync();
        }
        catch
        {
            // Güncelleme sırasında hata oluşursa tüm değişiklikler geri alınır[cite: 37].
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }

    // Veterineri pasife alır; geçmiş randevu ve ilişkili kayıtları korur[cite: 37].
    public async Task DeleteAsync(int id)
    {
        var veterinarian = await _unitOfWork.Veterinarians.GetByIdAsync(id)
            ?? throw new InvalidOperationException(
                $"Veteriner bulunamadı: {id}");

        // Veteriner fiziksel olarak silinmez; pasife alınır.
        // Böylece geçmiş randevu ve ilişkili kayıtlar korunur[cite: 37].
        _unitOfWork.Veterinarians.Delete(veterinarian);

        await _unitOfWork.SaveChangesAsync();
    }
}