using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using ModelContextProtocol.Server;
using VetClinic.Core.Entities;
using VetClinic.Services.Interfaces;

namespace VetClinic.MCP.Tools;

[McpServerToolType]
public class VetClinicTools(
    IHttpContextAccessor httpContextAccessor,
    IOwnerService ownerService,
    IPetService petService,
    IVeterinarianService veterinarianService,
    IServiceService serviceService,
    IAppointmentService appointmentService,
    IVaccineRecordService vaccineRecordService)
{
    private static readonly TimeZoneInfo TurkeyTimeZone = GetTurkeyTimeZone();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static TimeZoneInfo GetTurkeyTimeZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Turkey Standard Time"); }
        catch (TimeZoneNotFoundException)
        { return TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul"); }
    }

    // Kullanıcı kimliği araç parametresinden değil, doğrulanmış JWT'den alınır.
    private string? CurrentUserId =>
        httpContextAccessor.HttpContext?.User
            .FindFirstValue(ClaimTypes.NameIdentifier);

    // ─── 1. Okuma: uygun saatler ──────────────────────────────
    [McpServerTool(Name = "uygun_saatler")]
    [Description("Seçilen hizmet ve tarih için o gün boş olan veteriner ve saatleri listeler.")]
    public async Task<string> UygunSaatler(
        [Description("Hizmet numarası (Id)")] int hizmetId,
        [Description("Tarih, yyyy-MM-dd biçiminde. Örnek: 2026-12-15")] string tarih)
    {
        if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return "Tarih yyyy-MM-dd biçiminde olmalıdır. Örnek: 2026-12-15";

        if (date < TodayInTurkey())
            return "Geçmiş bir tarih için saat sorgulanamaz.";

        var service = await serviceService.GetByIdAsync(hizmetId);
        if (service == null || !service.IsActive)
            return "Hizmet bulunamadı veya aktif değil.";

        var result = new List<object>();
        var veterinarians = await veterinarianService.GetAllActiveAsync();

        foreach (var vet in veterinarians)
        {
            var vetServices = await serviceService.GetByVeterinarianIdAsync(vet.Id);
            if (!vetServices.Any(s => s.Id == hizmetId))
                continue;

            var slots = await appointmentService
                .GetAvailableSlotsAsync(vet.Id, hizmetId, date);
            var times = slots.Select(s => s.ToString("HH:mm")).ToList();

            if (times.Count > 0)
            {
                result.Add(new
                {
                    veterinerId = vet.Id,
                    veteriner = vet.User?.FullName,
                    klinik = vet.Clinic?.Name,
                    saatler = times
                });
            }
        }

        if (result.Count == 0)
            return "Bu hizmet ve tarih için uygun saat bulunamadı.";

        return JsonSerializer.Serialize(new
        {
            hizmet = service.Name,
            sureDakika = service.DurationMinutes,
            tarih,
            uygunVeterinerler = result
        }, JsonOptions);
    }

    // ─── 2. Okuma: aşı takvimi ────────────────────────────────
    [McpServerTool(Name = "asi_takvimi")]
    [Description("Kullanıcının evcil hayvanının geçmiş ve yaklaşan aşılarını döner.")]
    public async Task<string> AsiTakvimi(
        [Description("Evcil hayvanın adı. Örnek: Pamuk")] string hayvanAdi)
    {
        var userId = CurrentUserId;
        if (string.IsNullOrEmpty(userId))
            return "Kimlik doğrulanamadı.";

        var owner = await ownerService.GetByUserIdAsync(userId);
        if (owner == null)
            return "Hayvan sahibi profili bulunamadı.";

        // Arama yalnızca giriş yapan kullanıcının hayvanları içinde yapılır.
        var pets = (await petService.GetByOwnerIdAsync(owner.Id))
            .Where(p => string.Equals(p.Name, hayvanAdi,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (pets.Count == 0)
            return $"'{hayvanAdi}' adında size ait bir hayvan bulunamadı.";
        if (pets.Count > 1)
            return $"'{hayvanAdi}' adında birden fazla hayvanınız var. Lütfen sistemden ayırt edin.";

        var pet = pets[0];
        var vaccines = (await vaccineRecordService
            .GetByPetIdAsync(pet.Id, userId)).ToList();
        var today = TodayInTurkey();

        var past = vaccines
            .OrderByDescending(v => v.AdministeredDate)
            .Select(v => new
            {
                asi = v.VaccineName,
                uygulamaTarihi = v.AdministeredDate.ToString("dd.MM.yyyy"),
                not = v.Notes
            });

        var upcoming = vaccines
            .Where(v => v.NextDoseDate.HasValue)
            .OrderBy(v => v.NextDoseDate)
            .Select(v => new
            {
                asi = v.VaccineName,
                sonrakiDoz = v.NextDoseDate!.Value.ToString("dd.MM.yyyy"),
                vadesiGecti = v.NextDoseDate!.Value < today
            });

        return JsonSerializer.Serialize(new
        {
            hayvan = pet.Name,
            tur = pet.Species,
            gecmisAsilar = past,
            sonrakiDozlar = upcoming
        }, JsonOptions);
    }

    // ─── 3. Yazma: randevu oluştur ────────────────────────────
    [McpServerTool(Name = "randevu_olustur")]
    [Description("Bekliyor durumunda randevu oluşturur. Çakışma veya uygunsuzluk varsa nedenini açıklar.")]
    public async Task<string> RandevuOlustur(
        [Description("Evcil hayvanın adı. Örnek: Pamuk")] string hayvanAdi,
        [Description("Veteriner numarası (uygun_saatler sonucundaki veterinerId)")] int veterinerId,
        [Description("Hizmet numarası (Id)")] int hizmetId,
        [Description("Türkiye saatiyle başlangıç: yyyy-MM-dd HH:mm. Örnek: 2026-12-15 10:30")] string baslangic)
    {
        var userId = CurrentUserId;
        if (string.IsNullOrEmpty(userId))
            return "Kimlik doğrulanamadı.";

        if (!DateTime.TryParseExact(baslangic, "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var local))
            return "Başlangıç yyyy-MM-dd HH:mm biçiminde olmalıdır. Örnek: 2026-12-15 10:30";

        var owner = await ownerService.GetByUserIdAsync(userId);
        if (owner == null)
            return "Hayvan sahibi profili bulunamadı.";

        var pets = (await petService.GetByOwnerIdAsync(owner.Id))
            .Where(p => string.Equals(p.Name, hayvanAdi,
                StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (pets.Count == 0)
            return $"'{hayvanAdi}' adında size ait bir hayvan bulunamadı.";
        if (pets.Count > 1)
            return $"'{hayvanAdi}' adında birden fazla hayvanınız var. Lütfen sistemden ayırt edin.";

        var utcStart = TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(local, DateTimeKind.Unspecified),
            TurkeyTimeZone);

        var appointment = new Appointment
        {
            PetId = pets[0].Id,
            VeterinarianId = veterinerId,
            ServiceId = hizmetId,
            StartDateTime = utcStart
        };

        try
        {
            // MVC ve API ile aynı servis ve aynı iş kuralları kullanılır.
            var created = await appointmentService
                .CreateAsync(appointment, userId, "Member");

            return JsonSerializer.Serialize(new
            {
                mesaj = "Randevu oluşturuldu, onay bekleniyor.",
                randevuId = created.Id,
                durum = "Bekliyor",
                sureDakika = created.DurationMinutes,
                ucret = created.Price
            }, JsonOptions);
        }
        catch (InvalidOperationException ex)
        {
            return $"Randevu oluşturulamadı: {ex.Message}";
        }
        catch (UnauthorizedAccessException ex)
        {
            return $"Randevu oluşturulamadı: {ex.Message}";
        }
    }

    private static DateOnly TodayInTurkey() =>
        DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TurkeyTimeZone));
}