using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

// Klinik hizmet katalogunu ve veteriner-hizmet sorgularını yönetir.
public class ServiceService : IServiceService
{
    private readonly IUnitOfWork _unitOfWork;

    public ServiceService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Tüm klinik hizmetlerini getirir (pasif hizmetler dahil).
    public async Task<IEnumerable<Service>> GetAllAsync()
        => await _unitOfWork.Services.GetAllAsync();

    // Yalnızca aktif klinik hizmetlerini getirir.
    public async Task<IEnumerable<Service>> GetAllActiveAsync()
        => await _unitOfWork.Services.GetAllActiveAsync();

    // Belirli bir veterinerin sunabildiği aktif hizmetleri getirir.
    public async Task<IEnumerable<Service>> GetByVeterinarianIdAsync(int veterinarianId)
        => await _unitOfWork.Services.GetByVeterinarianIdAsync(veterinarianId);

    public async Task<Service?> GetByIdAsync(int id)
        => await _unitOfWork.Services.GetByIdAsync(id);

    public async Task<Service> CreateAsync(Service service)
    {
        await _unitOfWork.Services.AddAsync(service);
        await _unitOfWork.SaveChangesAsync();

        return service;
    }

    public async Task UpdateAsync(Service service)
    {
        _unitOfWork.Services.Update(service);
        await _unitOfWork.SaveChangesAsync();
    }

    // Geçmiş randevu bağını korumak için hizmeti pasife alır.
    public async Task DeleteAsync(int id)
    {
        var service = await _unitOfWork.Services.GetByIdAsync(id)
            ?? throw new InvalidOperationException(
                $"Hizmet bulunamadı: {id}");

        // Hizmet fiziksel olarak silinmez; pasife alınır.
        // Böylece geçmiş randevulardaki hizmet ilişkileri korunur.
        _unitOfWork.Services.Delete(service);

        await _unitOfWork.SaveChangesAsync();
    }
}
