using VetClinic.Core.Entities;
using VetClinic.Core.Enums;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

// Veteriner çalışma saatlerini çakışma ve aktif randevu etkisine göre yönetir.
public class WorkingHoursService : IWorkingHoursService
{
    private readonly IUnitOfWork _unitOfWork;
    private static readonly TimeZoneInfo TurkeyTimeZone = GetTurkeyTimeZone();

    public WorkingHoursService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    private static TimeZoneInfo GetTurkeyTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
        }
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

    // Saat aralığını günceller; ileri tarihli aktif randevu etkileniyorsa engeller.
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

        // İleri tarihli Pending / Approved randevular yeni saat aralığının dışında kalıyorsa uyar.
        var affectedCount = await CountConflictingFutureAppointmentsAsync(
            workingHours.VeterinarianId,
            workingHours.DayOfWeek,
            workingHours.StartTime,
            workingHours.EndTime);

        if (affectedCount > 0)
            throw new InvalidOperationException(
                $"Bu çalışma saati güncellemesi, ileri tarihte saat aralığı dışında kalan {affectedCount} adet aktif (Bekliyor/Onaylandı) randevuyu etkiliyor. Önce ilgili randevuları iptal edin veya reddedin.");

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

        // Pasife alınacak saat aralığında ileri tarihli Pending / Approved randevu varsa uyar.
        var affectedCount = await CountConflictingFutureAppointmentsAsync(
            workingHours.VeterinarianId,
            workingHours.DayOfWeek,
            workingHours.StartTime,
            workingHours.EndTime,
            onlyOutsideRange: false);

        if (affectedCount > 0)
            throw new InvalidOperationException(
                $"Bu çalışma saati pasife alınamaz; ilgili günde ileri tarihli {affectedCount} adet aktif (Bekliyor/Onaylandı) randevu bulunuyor. Önce ilgili randevuları iptal edin veya reddedin.");

        // Çalışma saati fiziksel olarak silinmez, pasife alınır.
        _unitOfWork.WorkingHours.Delete(workingHours);

        await _unitOfWork.SaveChangesAsync();
    }

    private async Task<int> CountConflictingFutureAppointmentsAsync(
        int veterinarianId,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        bool onlyOutsideRange = true)
    {
        var utcNow = DateTime.UtcNow;
        var appointments = await _unitOfWork.Appointments
            .GetByVeterinarianIdAsync(veterinarianId);

        return appointments.Count(a =>
            a.StartDateTime > utcNow &&
            (a.Status == AppointmentStatus.Pending || a.Status == AppointmentStatus.Approved) &&
            IsAppointmentAffected(a, dayOfWeek, startTime, endTime, onlyOutsideRange));
    }

    private static bool IsAppointmentAffected(
        Appointment appointment,
        DayOfWeek dayOfWeek,
        TimeOnly startTime,
        TimeOnly endTime,
        bool onlyOutsideRange)
    {
        var localStart = TimeZoneInfo.ConvertTimeFromUtc(
            DateTime.SpecifyKind(appointment.StartDateTime, DateTimeKind.Utc),
            TurkeyTimeZone);

        if (localStart.DayOfWeek != dayOfWeek)
            return false;

        var duration = appointment.DurationMinutes > 0 ? appointment.DurationMinutes : 30;
        var localEnd = localStart.AddMinutes(duration);

        var appStart = TimeOnly.FromDateTime(localStart);
        var appEnd = TimeOnly.FromDateTime(localEnd);

        if (!onlyOutsideRange)
            return true;

        var isInsideRange =
            localStart.Date == localEnd.Date &&
            startTime <= appStart &&
            endTime >= appEnd;

        return !isInsideRange;
    }
}