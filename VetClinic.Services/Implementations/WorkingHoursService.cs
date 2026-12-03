using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

public class WorkingHoursService : IWorkingHoursService
{
    private readonly IUnitOfWork _unitOfWork;

    public WorkingHoursService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Belirli bir veterinerin çalışma saatlerini getirir.
    public async Task<IEnumerable<WorkingHours>> GetByVeterinarianIdAsync(int veterinarianId)
        => await _unitOfWork.WorkingHours.GetByVeterinarianIdAsync(veterinarianId);

    public async Task<WorkingHours?> GetByIdAsync(int id)
        => await _unitOfWork.WorkingHours.GetByIdAsync(id);

    public async Task<WorkingHours> CreateAsync(WorkingHours workingHours)
    {
        // Başlangıç saati, bitiş saatinden önce olmalıdır.
        if (workingHours.StartTime >= workingHours.EndTime)
            throw new InvalidOperationException(
                "Başlangıç saati bitiş saatinden önce olmalıdır.");

        var existing = await _unitOfWork.WorkingHours
            .GetByVeterinarianIdAsync(workingHours.VeterinarianId);

        // Aynı veterinerin aynı gündeki çalışma saatlerinin
        // birbiriyle çakışıp çakışmadığı kontrol edilir.
        // İki zaman aralığı şu koşulda çakışır:
        // Yeni başlangıç < Mevcut bitiş ve Yeni bitiş > Mevcut başlangıç.
        var hasOverlap = existing.Any(w =>
            w.DayOfWeek == workingHours.DayOfWeek &&
            w.StartTime < workingHours.EndTime &&
            w.EndTime > workingHours.StartTime);

        if (hasOverlap)
            throw new InvalidOperationException(
                "Bu gün için çakışan bir çalışma saati zaten tanımlı.");

        await _unitOfWork.WorkingHours.AddAsync(workingHours);
        await _unitOfWork.SaveChangesAsync();

        return workingHours;
    }

    public async Task UpdateAsync(WorkingHours workingHours)
    {
        // Güncelleme öncesinde saat aralığının geçerli olduğu doğrulanır.
        if (workingHours.StartTime >= workingHours.EndTime)
            throw new InvalidOperationException(
                "Başlangıç saati bitiş saatinden önce olmalıdır.");

        var existingRecord = await _unitOfWork.WorkingHours
            .GetByIdAsync(workingHours.Id)
            ?? throw new InvalidOperationException("Çalışma saati bulunamadı.");

        var existingHours = await _unitOfWork.WorkingHours
            .GetByVeterinarianIdAsync(workingHours.VeterinarianId);

        // Güncellenen kayıt kendi kendisiyle karşılaştırılmaz.
        // Bunun dışındaki aynı güne ait çalışma saatleriyle çakışma aranır.
        var hasOverlap = existingHours.Any(w =>
            w.Id != workingHours.Id &&
            w.DayOfWeek == workingHours.DayOfWeek &&
            w.StartTime < workingHours.EndTime &&
            w.EndTime > workingHours.StartTime);

        if (hasOverlap)
            throw new InvalidOperationException(
                "Bu gün için çakışan bir çalışma saati zaten tanımlı.");

        // Yalnızca çalışma gün ve saatleri güncellenir.
        existingRecord.DayOfWeek = workingHours.DayOfWeek;
        existingRecord.StartTime = workingHours.StartTime;
        existingRecord.EndTime = workingHours.EndTime;

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var workingHours = await _unitOfWork.WorkingHours.GetByIdAsync(id)
            ?? throw new InvalidOperationException(
                $"Çalışma saati bulunamadı: {id}");

        // Çalışma saati fiziksel olarak silinmez, pasife alınır.
        _unitOfWork.WorkingHours.Delete(workingHours);

        await _unitOfWork.SaveChangesAsync();
    }
}
