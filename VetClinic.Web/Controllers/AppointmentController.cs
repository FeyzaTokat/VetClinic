using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Core.Enums;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Controllers;

[Authorize(Roles = "Member")]
public class AppointmentController : Controller
{
    private readonly IAppointmentService _appointmentService;
    private readonly IPetService _petService;
    private readonly IOwnerService _ownerService;
    private readonly IVeterinarianService _veterinarianService;
    private readonly IServiceService _serviceService;
    private readonly IClinicService _clinicService;

    public AppointmentController(
        IAppointmentService appointmentService,
        IPetService petService,
        IOwnerService ownerService,
        IVeterinarianService veterinarianService,
        IServiceService serviceService,
        IClinicService clinicService)
    {
        _appointmentService = appointmentService;
        _petService = petService;
        _ownerService = ownerService;
        _veterinarianService = veterinarianService;
        _serviceService = serviceService;
        _clinicService = clinicService;
    }

    private string UserId =>
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        ?? string.Empty;

    // GET: /Appointment
    public async Task<IActionResult> Index()
    {
        var owner = await _ownerService.GetByUserIdAsync(UserId);
        if (owner == null)
        {
            TempData["Error"] = "Hayvan sahibi profili bulunamadı.";
            return RedirectToAction("Index", "Home");
        }

        var pets = await _petService.GetByOwnerIdAsync(owner.Id);
        var allAppointments = new List<Appointment>();

        foreach (var pet in pets)
        {
            var petAppointments = await _appointmentService
                .GetByPetIdAsync(pet.Id, UserId, "Member");
            allAppointments.AddRange(petAppointments);
        }

        return View(allAppointments.OrderByDescending(a => a.StartDateTime));
    }

    // GET: /Appointment/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var appointment = await _appointmentService
            .GetWithDetailsAsync(id, UserId, "Member");

        if (appointment == null)
        {
            TempData["Error"] = "Randevu bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(appointment);
    }

    // GET: /Appointment/Book
    public async Task<IActionResult> Book()
    {
        var owner = await _ownerService.GetByUserIdAsync(UserId);
        if (owner == null)
        {
            TempData["Error"] = "Hayvan sahibi profili bulunamadı.";
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Pets = await _petService.GetByOwnerIdAsync(owner.Id);
        ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
        ViewBag.Services = await _serviceService.GetAllActiveAsync();

        return View();
    }

    // GET: /Appointment/GetVeterinarians?clinicId={clinicId}&serviceId={serviceId}
    public async Task<IActionResult> GetVeterinarians(int clinicId, int serviceId)
    {
        var veterinarians = await _veterinarianService.GetByClinicIdAsync(clinicId);

        var available = new List<object>();
        foreach (var vet in veterinarians)
        {
            var services = await _serviceService.GetByVeterinarianIdAsync(vet.Id);
            if (services.Any(s => s.Id == serviceId))
            {
                available.Add(new
                {
                    id = vet.Id,
                    name = vet.User?.FullName
                });
            }
        }

        return Json(available);
    }

    // GET: /Appointment/GetAvailableSlots?veterinarianId={veterinarianId}&serviceId={serviceId}&date={date}
    public async Task<IActionResult> GetAvailableSlots(
        int veterinarianId, int serviceId, DateOnly date)
    {
        try
        {
            var slots = await _appointmentService
                .GetAvailableSlotsAsync(veterinarianId, serviceId, date);

            return Json(slots.Select(s => s.ToString("HH:mm")));
        }
        catch (Exception ex)
        {
            return Json(new { error = ex.Message });
        }
    }

    // POST: /Appointment/Book
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(
        int petId, int veterinarianId, int serviceId,
        DateTime startDateTime)
    {
        try
        {
            var appointment = new Appointment
            {
                PetId = petId,
                VeterinarianId = veterinarianId,
                ServiceId = serviceId,
                StartDateTime = startDateTime.ToUniversalTime()
            };

            await _appointmentService.CreateAsync(appointment, UserId, "Member");
            TempData["Success"] = "Randevu başarıyla oluşturuldu. Onay bekleniyor.";
            return RedirectToAction(nameof(Index));
        }
        catch (UnauthorizedAccessException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        var owner = await _ownerService.GetByUserIdAsync(UserId);
        ViewBag.Pets = owner != null
            ? await _petService.GetByOwnerIdAsync(owner.Id)
            : new List<Pet>();
        ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
        ViewBag.Services = await _serviceService.GetAllActiveAsync();

        return View();
    }

    // POST: /Appointment/Cancel/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string? cancellationReason)
    {
        try
        {
            await _appointmentService.UpdateStatusAsync(
                id, AppointmentStatus.Cancelled,
                cancellationReason, UserId, "Member");
            TempData["Success"] = "Randevu iptal edildi.";
        }
        catch (UnauthorizedAccessException ex)
        {
            TempData["Error"] = ex.Message;
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}