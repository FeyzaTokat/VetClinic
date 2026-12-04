using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Enums;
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

    public DashboardController(
        IClinicService clinicService,
        IVeterinarianService veterinarianService,
        IAppointmentService appointmentService,
        IServiceService serviceService)
    {
        _clinicService = clinicService;
        _veterinarianService = veterinarianService;
        _appointmentService = appointmentService;
        _serviceService = serviceService;
    }

    // GET: /Admin/Dashboard
    public async Task<IActionResult> Index()
    {
        var clinics = await _clinicService.GetAllActiveAsync();
        var veterinarians = await _veterinarianService.GetAllActiveAsync();
        var appointments = await _appointmentService.GetAllAsync();
        var services = await _serviceService.GetAllActiveAsync();

        ViewBag.TotalClinics = clinics.Count();
        ViewBag.TotalVeterinarians = veterinarians.Count();
        ViewBag.TotalAppointments = appointments.Count();
        ViewBag.PendingAppointments = appointments
            .Count(a => a.Status == AppointmentStatus.Pending);
        ViewBag.ApprovedAppointments = appointments
            .Count(a => a.Status == AppointmentStatus.Approved);
        ViewBag.CompletedAppointments = appointments
            .Count(a => a.Status == AppointmentStatus.Completed);
        ViewBag.TotalRevenue = appointments
            .Where(a => a.Status == AppointmentStatus.Completed)
            .Sum(a => a.Price);
        ViewBag.TotalServices = services.Count();

        return View();
    }
}