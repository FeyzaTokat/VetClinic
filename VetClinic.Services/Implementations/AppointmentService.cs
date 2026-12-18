using VetClinic.Core.Entities;
using VetClinic.Core.Enums;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;

namespace VetClinic.Services.Implementations;

// Randevu oluşturma, çakışma/çalışma saati kontrolü ve durum geçişlerini yönetir.
public class AppointmentService : IAppointmentService
{
    private readonly IUnitOfWork _unitOfWork;

    // Randevu saatleri veritabanında UTC, çalışma saatleri ise Türkiye yerel saatindedir.
    private static readonly TimeZoneInfo TurkeyTimeZone =
        GetTurkeyTimeZone();

    public AppointmentService(IUnitOfWork unitOfWork)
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

    public async Task<IEnumerable<Appointment>> GetAllAsync()
    {
        // Bu metot yalnızca Admin yetkili controller/API uçlarından çağrılmalıdır.
        return await _unitOfWork.Appointments.GetAllAsync();
    }

    public async Task<IEnumerable<Appointment>> GetByPetIdAsync(
        int petId, string userId, string role)
    {
        var pet = await _unitOfWork.Pets.GetByIdAsync(petId)
            ?? throw new InvalidOperationException("Hayvan bulunamadı.");

        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            return await _unitOfWork.Appointments.GetByPetIdAsync(petId);
        }

        if (role.Equals("Member", StringComparison.OrdinalIgnoreCase))
        {
            var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
                ?? throw new InvalidOperationException(
                    "Hayvan sahibi profili bulunamadı.");

            if (pet.OwnerId != owner.Id)
                throw new UnauthorizedAccessException(
                    "Bu hayvana erişim yetkiniz yok.");

            return await _unitOfWork.Appointments.GetByPetIdAsync(petId);
        }

        if (role.Equals("Veterinarian", StringComparison.OrdinalIgnoreCase))
        {
            var veterinarianId = await GetVeterinarianIdAsync(userId);

            var appointments =
                await _unitOfWork.Appointments.GetByPetIdAsync(petId);

            return appointments.Where(a =>
                a.VeterinarianId == veterinarianId);
        }

        throw new UnauthorizedAccessException(
            "Randevulara erişim yetkiniz yok.");
    }

    public async Task<IEnumerable<Appointment>> GetByVeterinarianIdAsync(
        int veterinarianId, string userId, string role)
    {
        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            return await _unitOfWork.Appointments
                .GetByVeterinarianIdAsync(veterinarianId);
        }

        if (role.Equals("Veterinarian", StringComparison.OrdinalIgnoreCase))
        {
            var currentVeterinarianId =
                await GetVeterinarianIdAsync(userId);

            if (currentVeterinarianId != veterinarianId)
                throw new UnauthorizedAccessException(
                    "Başka bir veterinerin randevularına erişemezsiniz.");

            return await _unitOfWork.Appointments
                .GetByVeterinarianIdAsync(veterinarianId);
        }

        throw new UnauthorizedAccessException(
            "Bu işlem için yetkiniz yok.");
    }

    public async Task<Appointment?> GetByIdAsync(
        int id, string userId, string role)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(id);

        if (appointment == null)
            return null;

        await CheckAppointmentAccessAsync(appointment, userId, role);

        return appointment;
    }

    public async Task<Appointment?> GetWithDetailsAsync(
        int id, string userId, string role)
    {
        var appointment =
            await _unitOfWork.Appointments.GetWithDetailsAsync(id);

        if (appointment == null)
            return null;

        await CheckAppointmentAccessAsync(appointment, userId, role);

        return appointment;
    }

    // Rol ve sahiplik kontrolü yaparak yeni randevu kaydı oluşturur.
    public async Task<Appointment> CreateAsync(
        Appointment appointment, string userId, string role)
    {
        if (!role.Equals("Member", StringComparison.OrdinalIgnoreCase) &&
            !role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "Randevu oluşturma yetkiniz yok.");
        }

        var pet = await _unitOfWork.Pets.GetByIdAsync(appointment.PetId)
            ?? throw new InvalidOperationException("Hayvan bulunamadı.");

        if (!pet.IsActive)
            throw new InvalidOperationException("Seçilen hayvan aktif değil.");

        // Üye yalnızca kendi hayvanı için randevu oluşturabilir.
        if (role.Equals("Member", StringComparison.OrdinalIgnoreCase))
        {
            var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
                ?? throw new InvalidOperationException(
                    "Hayvan sahibi profili bulunamadı.");

            if (pet.OwnerId != owner.Id)
                throw new UnauthorizedAccessException(
                    "Bu hayvan için randevu oluşturamazsınız.");
        }

        var veterinarian =
            await _unitOfWork.Veterinarians.GetByIdAsync(
                appointment.VeterinarianId)
            ?? throw new InvalidOperationException("Veteriner bulunamadı.");

        if (!veterinarian.IsActive)
            throw new InvalidOperationException(
                "Seçilen veteriner aktif değil.");

        var service =
            await _unitOfWork.Services.GetByIdAsync(appointment.ServiceId)
            ?? throw new InvalidOperationException("Hizmet bulunamadı.");

        if (!service.IsActive)
            throw new InvalidOperationException(
                "Seçilen hizmet aktif değil.");

        // Seçilen veterinerin bu hizmeti sunup sunmadığı kontrol edilir.
        var vetServices = await _unitOfWork.Services
            .GetByVeterinarianIdAsync(appointment.VeterinarianId);

        if (!vetServices.Any(s => s.Id == appointment.ServiceId))
            throw new InvalidOperationException(
                "Seçilen veteriner bu hizmeti veremiyor.");

        // Randevu başlangıç zamanı UTC olarak kabul edilir.
        appointment.StartDateTime =
            DateTime.SpecifyKind(
                appointment.StartDateTime, DateTimeKind.Utc);

        if (appointment.StartDateTime <= DateTime.UtcNow)
            throw new InvalidOperationException(
                "Randevu geçmiş bir tarihe oluşturulamaz.");

        // Randevu oluşturulurken fiyat ve süre o anki değerleriyle saklanır.
        appointment.ClinicId = veterinarian.ClinicId;
        appointment.DurationMinutes = service.DurationMinutes;
        appointment.Price = service.Price;

        var endTime = appointment.StartDateTime
            .AddMinutes(appointment.DurationMinutes);

        // Yeni randevunun UTC saatleri, çalışma saati kontrolü için Türkiye
        // yerel saatine dönüştürülür.
        var localStartTime = TimeZoneInfo.ConvertTimeFromUtc(
            appointment.StartDateTime, TurkeyTimeZone);

        var localEndTime = TimeZoneInfo.ConvertTimeFromUtc(
            endTime, TurkeyTimeZone);

        if (localStartTime.Date != localEndTime.Date)
            throw new InvalidOperationException(
                "Randevu aynı gün içerisinde tamamlanmalıdır.");

        var workingHours = await _unitOfWork.WorkingHours
            .GetByVeterinarianIdAsync(appointment.VeterinarianId);

        var appointmentDay = localStartTime.DayOfWeek;
        var appointmentStart = TimeOnly.FromDateTime(localStartTime);
        var appointmentEnd = TimeOnly.FromDateTime(localEndTime);

        var isWithinWorkingHours = workingHours.Any(w =>
            w.DayOfWeek == appointmentDay &&
            w.IsActive &&
            w.StartTime <= appointmentStart &&
            w.EndTime >= appointmentEnd);

        if (!isWithinWorkingHours)
            throw new InvalidOperationException(
                "Randevu veterinerin çalışma saatleri dışında.");

        // Çakışma kontrolü UTC saatleri üzerinden yapılır.
        var hasOverlap = await _unitOfWork.Appointments
            .HasOverlappingAppointmentAsync(
                appointment.VeterinarianId,
                appointment.StartDateTime,
                endTime);

        if (hasOverlap)
            throw new InvalidOperationException(
                "Seçilen saatte veterinerin başka bir randevusu bulunuyor.");

        appointment.Status = AppointmentStatus.Pending;
        appointment.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.Appointments.AddAsync(appointment);
        await _unitOfWork.SaveChangesAsync();

        return appointment;
    }

    // İzinli durum geçişlerini doğrular ve iptal/red gerekçesini kaydeder.
    public async Task UpdateStatusAsync(
        int id,
        AppointmentStatus status,
        string? reason,
        string userId,
        string role)
    {
        var appointment =
            await _unitOfWork.Appointments.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Randevu bulunamadı.");

        await CheckAppointmentAccessAsync(appointment, userId, role);

        // Üye yalnızca kendi randevusunu iptal edebilir.
        if (role.Equals("Member", StringComparison.OrdinalIgnoreCase) &&
            status != AppointmentStatus.Cancelled)
        {
            throw new UnauthorizedAccessException(
                "Üyeler yalnızca kendi randevularını iptal edebilir.");
        }

        // Durum geçişleri belirlenen iş kurallarına göre sınırlandırılır.
        var validTransition = (appointment.Status, status) switch
        {
            (AppointmentStatus.Pending, AppointmentStatus.Approved) => true,
            (AppointmentStatus.Pending, AppointmentStatus.Rejected) => true,
            (AppointmentStatus.Pending, AppointmentStatus.Cancelled) => true,
            (AppointmentStatus.Approved, AppointmentStatus.Completed) => true,
            (AppointmentStatus.Approved, AppointmentStatus.Rejected) => true,
            (AppointmentStatus.Approved, AppointmentStatus.Cancelled) => true,
            _ => false
        };

        if (!validTransition)
            throw new InvalidOperationException(
                $"'{appointment.Status}' durumundan '{status}' durumuna geçiş yapılamaz.");

        if (status == AppointmentStatus.Rejected)
            appointment.RejectionReason = reason;
        else if (status == AppointmentStatus.Cancelled)
            appointment.CancellationReason = reason;

        appointment.Status = status;
        appointment.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Appointments.Update(appointment);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task AddExaminationNoteAsync(
        int id, string note, string userId, string role)
    {
        if (!role.Equals("Admin", StringComparison.OrdinalIgnoreCase) &&
            !role.Equals("Veterinarian", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException(
                "Muayene notu ekleme yetkiniz yok.");
        }

        if (string.IsNullOrWhiteSpace(note))
            throw new ArgumentException(
                "Muayene notu boş olamaz.", nameof(note));

        var appointment =
            await _unitOfWork.Appointments.GetByIdAsync(id)
            ?? throw new InvalidOperationException("Randevu bulunamadı.");

        await CheckAppointmentAccessAsync(appointment, userId, role);

        if (appointment.Status != AppointmentStatus.Approved)
            throw new InvalidOperationException(
                "Muayene notu yalnızca onaylanmış randevulara eklenebilir.");

        appointment.ExaminationNote = note;
        appointment.Status = AppointmentStatus.Completed;
        appointment.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Appointments.Update(appointment);
        await _unitOfWork.SaveChangesAsync();
    }

    // Çalışma saatleri ve mevcut randevulara göre uygun UTC/yerel slotları üretir.
    public async Task<IEnumerable<DateTime>> GetAvailableSlotsAsync(
        int veterinarianId, int serviceId, DateOnly date)
    {
        var veterinarian =
            await _unitOfWork.Veterinarians.GetByIdAsync(veterinarianId)
            ?? throw new InvalidOperationException("Veteriner bulunamadı.");

        if (!veterinarian.IsActive)
            throw new InvalidOperationException(
                "Seçilen veteriner aktif değil.");

        var service =
            await _unitOfWork.Services.GetByIdAsync(serviceId)
            ?? throw new InvalidOperationException("Hizmet bulunamadı.");

        if (!service.IsActive)
            throw new InvalidOperationException(
                "Seçilen hizmet aktif değil.");

        var vetServices = await _unitOfWork.Services
            .GetByVeterinarianIdAsync(veterinarianId);

        if (!vetServices.Any(s => s.Id == serviceId))
            throw new InvalidOperationException(
                "Seçilen veteriner bu hizmeti veremiyor.");

        var workingHours = await _unitOfWork.WorkingHours
            .GetByVeterinarianIdAsync(veterinarianId);

        var todayHours = workingHours
            .Where(w => w.DayOfWeek == date.DayOfWeek && w.IsActive)
            .ToList();

        if (!todayHours.Any())
            return Enumerable.Empty<DateTime>();

        var slots = new List<DateTime>();

        foreach (var hours in todayHours)
        {
            var current = date.ToDateTime(hours.StartTime);
            var end = date.ToDateTime(hours.EndTime);

            while (current.AddMinutes(service.DurationMinutes) <= end)
            {
                var slotEnd = current.AddMinutes(service.DurationMinutes);

                // Slotlar Türkiye yerel saatinde oluşturulur.
                // Veritabanındaki randevularla karşılaştırmak için UTC'ye çevrilir.
                var utcStart = TimeZoneInfo.ConvertTimeToUtc(
                    DateTime.SpecifyKind(current, DateTimeKind.Unspecified),
                    TurkeyTimeZone);

                var utcEnd = TimeZoneInfo.ConvertTimeToUtc(
                    DateTime.SpecifyKind(slotEnd, DateTimeKind.Unspecified),
                    TurkeyTimeZone);

                var hasOverlap = await _unitOfWork.Appointments
                    .HasOverlappingAppointmentAsync(
                        veterinarianId, utcStart, utcEnd);

                if (!hasOverlap && utcStart > DateTime.UtcNow)
                {
                    // Arayüzde gösterilmek üzere yerel saat korunur.
                    slots.Add(current);
                }

                current = current.AddMinutes(15);
            }
        }

        return slots;
    }

    // Randevunun mevcut kullanıcı tarafından görüntülenip görüntülenemeyeceğini kontrol eder.
    private async Task CheckAppointmentAccessAsync(
        Appointment appointment, string userId, string role)
    {
        if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            return;

        if (role.Equals("Member", StringComparison.OrdinalIgnoreCase))
        {
            var owner = await _unitOfWork.Owners.GetByUserIdAsync(userId)
                ?? throw new InvalidOperationException(
                    "Hayvan sahibi profili bulunamadı.");

            var pet = await _unitOfWork.Pets.GetByIdAsync(appointment.PetId)
                ?? throw new InvalidOperationException("Hayvan bulunamadı.");

            if (pet.OwnerId != owner.Id)
                throw new UnauthorizedAccessException(
                    "Bu randevuya erişim yetkiniz yok.");

            return;
        }

        if (role.Equals("Veterinarian", StringComparison.OrdinalIgnoreCase))
        {
            var veterinarian = await _unitOfWork.Veterinarians
                .GetByIdAsync(appointment.VeterinarianId);

            if (veterinarian == null || veterinarian.UserId != userId)
                throw new UnauthorizedAccessException(
                    "Bu randevuya erişim yetkiniz yok.");

            return;
        }

        throw new UnauthorizedAccessException(
            "Bu randevuya erişim yetkiniz yok.");
    }

    private async Task<int> GetVeterinarianIdAsync(string userId)
    {
        var veterinarians =
            await _unitOfWork.Veterinarians.GetAllActiveAsync();

        var veterinarian = veterinarians.FirstOrDefault(v =>
            v.UserId == userId);

        return veterinarian?.Id
            ?? throw new InvalidOperationException(
                "Veteriner profili bulunamadı.");
    }
}
