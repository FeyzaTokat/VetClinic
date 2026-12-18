using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

// Üyenin kendi hayvan kayıtları için CRUD ve sahiplik kontrollerini yürütür.
public class PetService : IPetService
{
    private readonly IUnitOfWork _unitOfWork;

    public PetService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Pet>> GetByOwnerIdAsync(int ownerId)
        => await _unitOfWork.Pets.GetByOwnerIdAsync(ownerId);

    public async Task<Pet?> GetByIdAsync(int id)
        => await _unitOfWork.Pets.GetByIdAsync(id);

    // Hayvanın aşı kayıtlarıyla birlikte görüntülenmesini sağlar.
    public async Task<Pet?> GetWithVaccinesAsync(int id)
        => await _unitOfWork.Pets.GetWithVaccinesAsync(id);

    // Hayvanın randevularıyla birlikte görüntülenmesini sağlar.
    public async Task<Pet?> GetWithAppointmentsAsync(int id)
        => await _unitOfWork.Pets.GetWithAppointmentsAsync(id);

    public async Task<Pet> CreateAsync(Pet pet, string userId)
    {
        // Giriş yapan kullanıcının hayvan sahibi profili bulunur.
        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
            ?? throw new InvalidOperationException(
                "Hayvan sahibi profili bulunamadı.");

        // OwnerId kullanıcıdan alınmaz; giriş yapan kullanıcının
        // kendi Owner kaydından belirlenir.
        pet.OwnerId = owner.Id;

        await _unitOfWork.Pets.AddAsync(pet);
        await _unitOfWork.SaveChangesAsync();

        return pet;
    }

    // OwnerId'yi koruyarak izinli alanları günceller.
    public async Task UpdateAsync(Pet pet, string userId)
    {
        var existing = await _unitOfWork.Pets.GetByIdAsync(pet.Id)
            ?? throw new InvalidOperationException("Hayvan bulunamadı.");

        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
            ?? throw new InvalidOperationException(
                "Hayvan sahibi profili bulunamadı.");

        // Kullanıcı yalnızca kendisine ait hayvanın bilgilerini güncelleyebilir.
        if (existing.OwnerId != owner.Id)
            throw new UnauthorizedAccessException(
                "Bu hayvana erişim yetkiniz yok.");

        // Gelen nesnenin tamamı güncellenmez.
        // Böylece OwnerId gibi değiştirilmemesi gereken alanlar korunur.
        existing.Name = pet.Name;
        existing.Species = pet.Species;
        existing.Breed = pet.Breed;
        existing.BirthDate = pet.BirthDate;
        existing.Weight = pet.Weight;

        await _unitOfWork.SaveChangesAsync();
    }

    // Hayvanı pasife alır; geçmiş randevu ve aşı ilişkilerini korur.
    public async Task DeleteAsync(int id, string userId)
    {
        var pet = await _unitOfWork.Pets.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Hayvan bulunamadı.");

        var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
            ?? throw new InvalidOperationException(
                "Hayvan sahibi profili bulunamadı.");

        // Kullanıcının başka bir hayvanı silmesi engellenir.
        if (pet.OwnerId != owner.Id)
            throw new UnauthorizedAccessException(
                "Bu hayvana erişim yetkiniz yok.");

        // Hayvan fiziksel olarak silinmez; IsActive=false yapılarak
        // pasife alınır ve geçmiş kayıtları korunur.
        _unitOfWork.Pets.Delete(pet);

        await _unitOfWork.SaveChangesAsync();
    }
}
