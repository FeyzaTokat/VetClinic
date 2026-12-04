using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Enums;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AppointmentController : Controller
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    // GET: /Admin/Appointment
    public async Task<IActionResult> Index()
    {
        var appointments = await _appointmentService.GetAllAsync();
        return View(appointments);
    }

    // GET: /Admin/Appointment/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        var appointment = await _appointmentService.GetWithDetailsAsync(id, userId, "Admin");
        if (appointment == null)
        {
            TempData["Error"] = "Randevu bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(appointment);
    }

    // POST: /Admin/Appointment/Approve/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        try
        {
            await _appointmentService.UpdateStatusAsync(
                id, AppointmentStatus.Approved, null, userId, "Admin");
            TempData["Success"] = "Randevu onaylandı.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Appointment/Reject/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, string? rejectionReason)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        try
        {
            await _appointmentService.UpdateStatusAsync(
                id, AppointmentStatus.Rejected, rejectionReason, userId, "Admin");
            TempData["Success"] = "Randevu reddedildi.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Appointment/Cancel/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id, string? cancellationReason)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        try
        {
            await _appointmentService.UpdateStatusAsync(
                id, AppointmentStatus.Cancelled, cancellationReason, userId, "Admin");
            TempData["Success"] = "Randevu iptal edildi.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    // POST: /Admin/Appointment/AddExaminationNote/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddExaminationNote(int id, string note)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;

        try
        {
            await _appointmentService.AddExaminationNoteAsync(id, note, userId, "Admin");
            TempData["Success"] = "Muayene notu eklendi.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Details), new { id });
    }
}