using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Enums;
using VetClinic.Infrastructure.Data;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly IClinicService _clinicService;
    private readonly IVeterinarianService _veterinarianService;
    private readonly IAppointmentService _appointmentService;
    private readonly IServiceService _serviceService;
    private readonly VetClinicDbContext _context;

    public DashboardController(
        IClinicService clinicService,
        IVeterinarianService veterinarianService,
        IAppointmentService appointmentService,
        IServiceService serviceService,
        VetClinicDbContext context)
    {
        _clinicService = clinicService;
        _veterinarianService = veterinarianService;
        _appointmentService = appointmentService;
        _serviceService = serviceService;
        _context = context;
    }

    // GET: /Admin/Dashboard
    public async Task<IActionResult> Index()
    {
        var clinics = await _clinicService.GetAllActiveAsync();
        var veterinarians = await _veterinarianService.GetAllActiveAsync();
        var appointments = (await _appointmentService.GetAllAsync()).ToList();
        var services = await _serviceService.GetAllActiveAsync();
        var pets = await _context.Pets
                    .Include(p => p.Owner)
                        .ThenInclude(o => o.User)
                    .Include(p => p.VaccineRecords)
                    .Include(p => p.Appointments)
                        .ThenInclude(a => a.Service)
                    .Include(p => p.Appointments)
                        .ThenInclude(a => a.Veterinarian)
                            .ThenInclude(v => v.User)
                    .OrderByDescending(p => p.Id)
                    .ToListAsync();

        // Temel İstatistikler
        ViewBag.TotalClinics = clinics.Count();
        ViewBag.TotalVeterinarians = veterinarians.Count();
        ViewBag.TotalServices = services.Count();
        ViewBag.TotalPets = pets.Count;

        ViewBag.TotalAppointments = appointments.Count;
        ViewBag.PendingAppointments = appointments.Count(a => a.Status == AppointmentStatus.Pending);
        ViewBag.ApprovedAppointments = appointments.Count(a => a.Status == AppointmentStatus.Approved);
        ViewBag.CompletedAppointments = appointments.Count(a => a.Status == AppointmentStatus.Completed);
        ViewBag.TotalRevenue = appointments
            .Where(a => a.Status == AppointmentStatus.Completed)
            .Sum(a => a.Price);

        // Hayvan Türü Yüzdeleri (Halka Grafik İçin)
        int totalPets = pets.Count;
        int catCount = pets.Count(p => p.Species != null && p.Species.Trim().Equals("Kedi", StringComparison.OrdinalIgnoreCase));
        int dogCount = pets.Count(p => p.Species != null && p.Species.Trim().Equals("Köpek", StringComparison.OrdinalIgnoreCase));
        int otherPetCount = Math.Max(0, totalPets - catCount - dogCount);

        int catPercent = totalPets > 0 ? (int)Math.Round(catCount * 100.0 / totalPets) : 0;
        int dogPercent = totalPets > 0 ? (int)Math.Round(dogCount * 100.0 / totalPets) : 0;
        int otherPercent = totalPets > 0 ? Math.Max(0, 100 - catPercent - dogPercent) : 0;

        ViewBag.CatCount = catCount;
        ViewBag.DogCount = dogCount;
        ViewBag.OtherPetCount = otherPetCount;
        ViewBag.CatPercent = catPercent;
        ViewBag.DogPercent = dogPercent;
        ViewBag.OtherPercent = otherPercent;

        // Randevu Başarı / Tamamlanma Oranı
        int totalApp = appointments.Count;
        int activeOrDoneApp = appointments.Count(a => a.Status == AppointmentStatus.Completed || a.Status == AppointmentStatus.Approved);
        ViewBag.AppointmentSuccessRate = totalApp > 0 ? (int)Math.Round(activeOrDoneApp * 100.0 / totalApp) : 0;

        // Son Kayıtlı Hayvanlar ve Son Randevular
        ViewBag.RecentPets = pets.Take(6).ToList();
        ViewBag.AllPets = pets;
        ViewBag.RecentAppointments = appointments
            .OrderByDescending(a => a.StartDateTime)
            .Take(5)
            .ToList();

        return View();
    }
}