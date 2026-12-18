using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

// Aşı kayıtlarında sahiplik ve doz tarihi sırası doğrulamasını yapar.
public class VaccineRecordService : IVaccineRecordService
{
    private readonly IUnitOfWork _unitOfWork;

    public VaccineRecordService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<VaccineRecord>> GetByPetIdAsync(int petId, string userId)
    {
        // Giriş yapan kullanıcının hayvan sahibi profili bulunur.
        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Hayvan sahibi profili bulunamadı.");

        var pet = await _unitOfWork.Pets.GetByIdAsync(petId)
            ?? throw new InvalidOperationException("Hayvan bulunamadı.");

        // Kullanıcının yalnızca kendi hayvanlarının aşı kayıtlarını
        // görüntüleyebilmesi için sahiplik kontrolü yapılır.
        if (pet.OwnerId != owner.Id)
            throw new UnauthorizedAccessException("Bu hayvana erişim yetkiniz yok.");

        return await _unitOfWork.VaccineRecords.GetByPetIdAsync(petId);
    }

    // Belirtilen gün sayısı içerisindeki yaklaşan aşıları getirir.
    public async Task<IEnumerable<VaccineRecord>> GetUpcomingAsync(int daysAhead)
        => await _unitOfWork.VaccineRecords.GetUpcomingAsync(daysAhead);

    public async Task<VaccineRecord?> GetByIdAsync(int id, string userId)
    {
        var record = await _unitOfWork.VaccineRecords.GetByIdAsync(id);

        // Kayıt bulunamazsa null döndürülür.
        if (record == null) return null;

        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Hayvan sahibi profili bulunamadı.");

        // Aşı kaydının bağlı olduğu hayvanın sahibi kontrol edilir.
        if (record.Pet.OwnerId != owner.Id)
            throw new UnauthorizedAccessException("Bu kayda erişim yetkiniz yok.");

        return record;
    }

    public async Task<VaccineRecord> CreateAsync(VaccineRecord vaccineRecord, string userId)
    {
        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Hayvan sahibi profili bulunamadı.");

        var pet = await _unitOfWork.Pets.GetByIdAsync(vaccineRecord.PetId)
            ?? throw new InvalidOperationException("Hayvan bulunamadı.");

        // Kullanıcının başka bir kişiye ait hayvana aşı kaydı
        // eklemesi engellenir.
        if (pet.OwnerId != owner.Id)
            throw new UnauthorizedAccessException("Bu hayvana erişim yetkiniz yok.");

        // Sonraki doz tarihi, mevcut aşının uygulama tarihinden
        // daha ileri bir tarih olmalıdır.
        if (vaccineRecord.NextDoseDate.HasValue &&
            vaccineRecord.NextDoseDate <= vaccineRecord.AdministeredDate)
            throw new InvalidOperationException(
                "Sonraki doz tarihi, uygulama tarihinden sonra olmalıdır.");

        await _unitOfWork.VaccineRecords.AddAsync(vaccineRecord);
        await _unitOfWork.SaveChangesAsync();

        return vaccineRecord;
    }

    public async Task UpdateAsync(VaccineRecord vaccineRecord, string userId)
    {
        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
            ?? throw new InvalidOperationException("Hayvan sahibi profili bulunamadı.");

        var existing = await _unitOfWork.VaccineRecords.GetByIdAsync(vaccineRecord.Id)
            ?? throw new InvalidOperationException("Aşı kaydı bulunamadı.");

        // Mevcut aşı kaydının bağlı olduğu hayvanın sahipliği doğrulanır.
        if (existing.Pet.OwnerId != owner.Id)
            throw new UnauthorizedAccessException("Bu kayda erişim yetkiniz yok.");

        // Sonraki doz tarihi için tarih doğrulaması yapılır.
        if (vaccineRecord.NextDoseDate.HasValue &&
            vaccineRecord.NextDoseDate <= vaccineRecord.AdministeredDate)
            throw new InvalidOperationException(
                "Sonraki doz tarihi, uygulama tarihinden sonra olmalıdır.");

        _unitOfWork.VaccineRecords.Update(vaccineRecord);
        await _unitOfWork.SaveChangesAsync();
    }
}
