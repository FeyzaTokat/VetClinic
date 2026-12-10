using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.DTOs.Appointment;
using VetClinic.Core.Enums;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Controllers.Api;

[ApiController]
[Route("api/appointments")]
[Authorize(Roles = "Admin")]
public class AppointmentApiController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly IServiceService _serviceService;

    public AppointmentApiController(
        IAppointmentService appointmentService,
        IServiceService serviceService)
    {
        _appointmentService = appointmentService;
        _serviceService = serviceService;
    }

    // GET: /api/appointments/report?serviceId={serviceId}
    [HttpGet("report")]
    public async Task<IActionResult> GetReport([FromQuery] int? serviceId)
    {
        var appointments = await _appointmentService.GetAllAsync();
        var services = await _serviceService.GetAllAsync();

        // Ciro hesaplamasında yalnızca tamamlanan randevular dikkate alınır.
        var completedAppointments = appointments
            .Where(a => a.Status == AppointmentStatus.Completed);

        if (serviceId.HasValue && serviceId > 0)
            completedAppointments = completedAppointments
                .Where(a => a.ServiceId == serviceId.Value);

        var result = completedAppointments
            .GroupBy(a => a.ServiceId)
            .Select(g =>
            {
                var service = services.FirstOrDefault(s => s.Id == g.Key);
                return new AppointmentReportDto
                {
                    ServiceId = g.Key,
                    ServiceName = service?.Name ?? string.Empty,
                    TotalAppointments = appointments
                        .Count(a => a.ServiceId == g.Key),
                    CompletedAppointments = g.Count(),
                    TotalRevenue = g.Sum(a => a.Price)
                };
            })
            .OrderByDescending(r => r.TotalRevenue)
            .ToList();

        return Ok(result);
    }
}