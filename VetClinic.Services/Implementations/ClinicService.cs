using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

// Klinik kayıtlarını ve soft-delete (pasife alma) akışını yönetir.
public class ClinicService : IClinicService
{
    private readonly IUnitOfWork _unitOfWork;

    public ClinicService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Tüm klinikleri getirir (pasif klinikler de dahil).
    public async Task<IEnumerable<Clinic>> GetAllAsync()
        => await _unitOfWork.Clinics.GetAllAsync();

    // Yalnızca aktif klinikleri getirir.
    public async Task<IEnumerable<Clinic>> GetAllActiveAsync()
        => await _unitOfWork.Clinics.GetAllActiveAsync();

    public async Task<Clinic?> GetByIdAsync(int id)
        => await _unitOfWork.Clinics.GetByIdAsync(id);

    public async Task<Clinic> CreateAsync(Clinic clinic)
    {
        await _unitOfWork.Clinics.AddAsync(clinic);
        await _unitOfWork.SaveChangesAsync();

        return clinic;
    }

    public async Task UpdateAsync(Clinic clinic)
    {
        _unitOfWork.Clinics.Update(clinic);
        await _unitOfWork.SaveChangesAsync();
    }

    // Kliniği fiziksel silmek yerine pasife alır.
    public async Task DeleteAsync(int id)
    {
        var clinic = await _unitOfWork.Clinics.GetByIdAsync(id)
            ?? throw new InvalidOperationException($"Klinik bulunamadı: {id}");

        // Klinik fiziksel olarak silinmez; IsActive değeri false yapılarak
        // pasife alınır. Böylece geçmiş randevu ve kayıtlarla ilişkisi korunur.
        _unitOfWork.Clinics.Delete(clinic);

        await _unitOfWork.SaveChangesAsync();
    }
}
