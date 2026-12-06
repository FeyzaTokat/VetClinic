using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Enums;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Areas.Veterinarian.Controllers;

[Area("Veterinarian")]
[Authorize(Roles = "Veterinarian")]
public class AppointmentController : Controller
{
    private readonly IAppointmentService _appointmentService;
    private readonly IVeterinarianService _veterinarianService;

    public AppointmentController(
        IAppointmentService appointmentService,
        IVeterinarianService veterinarianService)
    {
        _appointmentService = appointmentService;
        _veterinarianService = veterinarianService;
    }

    private string UserId =>
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        ?? string.Empty;

    // GET: /Veterinarian/Appointment
    public async Task<IActionResult> Index()
    {
        var veterinarian = await _veterinarianService.GetByUserIdAsync(UserId);
        if (veterinarian == null)
        {
            TempData["Error"] = "Veteriner profili bulunamadı.";
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        var appointments = await _appointmentService
            .GetByVeterinarianIdAsync(veterinarian.Id, UserId, "Veterinarian");

        return View(appointments);
    }

    // GET: /Veterinarian/Appointment/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var appointment = await _appointmentService
            .GetWithDetailsAsync(id, UserId, "Veterinarian");

        if (appointment == null)
        {
            TempData["Error"] = "Randevu bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        return View(appointment);
    }

    // POST: /Veterinarian/Appointment/Approve/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        try
        {
            await _appointmentService.UpdateStatusAsync(
                id, AppointmentStatus.Approved, null, UserId, "Veterinarian");
            TempData["Success"] = "Randevu onaylandı.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Veterinarian/Appointment/Reject/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? rejectionReason)
    {
        try
        {
            await _appointmentService.UpdateStatusAsync(
                id, AppointmentStatus.Rejected, rejectionReason, UserId, "Veterinarian");
            TempData["Success"] = "Randevu reddedildi.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Veterinarian/Appointment/AddExaminationNote/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExaminationNote(int id, string note)
    {
        try
        {
            await _appointmentService
                .AddExaminationNoteAsync(id, note, UserId, "Veterinarian");
            TempData["Success"] = "Muayene notu eklendi ve randevu tamamlandı.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }
}