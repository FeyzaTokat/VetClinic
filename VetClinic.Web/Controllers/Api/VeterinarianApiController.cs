using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.DTOs.Veterinarian;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Controllers.Api;

[ApiController]
[Route("api/veterinarians")]
public class VeterinarianApiController : ControllerBase
{
    private readonly IVeterinarianService _veterinarianService;
    private readonly IServiceService _serviceService;
    private readonly IAppointmentService _appointmentService;

    public VeterinarianApiController(
        IVeterinarianService veterinarianService,
        IServiceService serviceService,
        IAppointmentService appointmentService)
    {
        _veterinarianService = veterinarianService;
        _serviceService = serviceService;
        _appointmentService = appointmentService;
    }

    // GET: /api/veterinarians
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var veterinarians = await _veterinarianService.GetAllActiveAsync();

        var result = veterinarians.Select(v => new VeterinarianDto
        {
            Id = v.Id,
            FullName = v.User?.FullName ?? string.Empty,
            Email = v.User?.Email ?? string.Empty,
            Bio = v.Bio,
            ClinicName = v.Clinic?.Name ?? string.Empty,
            ClinicId = v.ClinicId,
            Specializations = v.VeterinarianSpecializations?
                .Select(vs => vs.Specialization?.Name ?? string.Empty)
                .ToList() ?? new(),
            Services = v.VeterinarianServices?
                .Where(vs => vs.IsActive)
                .Select(vs => vs.Service?.Name ?? string.Empty)
                .ToList() ?? new(),
            IsActive = v.IsActive
        });

        return Ok(result);
    }

    // GET: /api/veterinarians/available?serviceId={serviceId}&date={date}
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable(
        [FromQuery] int serviceId,
        [FromQuery] DateOnly date)
    {
        if (serviceId <= 0)
            return BadRequest("Geçerli bir hizmet ID'si giriniz.");

        if (date < DateOnly.FromDateTime(DateTime.Today))
            return BadRequest("Geçmiş bir tarih seçilemez.");

        var veterinarians = await _veterinarianService.GetAllActiveAsync();
        var result = new List<AvailableVeterinarianDto>();

        foreach (var vet in veterinarians)
        {
            var services = await _serviceService
                .GetByVeterinarianIdAsync(vet.Id);

            if (!services.Any(s => s.Id == serviceId))
                continue;

            var slots = await _appointmentService
                .GetAvailableSlotsAsync(vet.Id, serviceId, date);

            result.Add(new AvailableVeterinarianDto
            {
                Id = vet.Id,
                FullName = vet.User?.FullName ?? string.Empty,
                ClinicName = vet.Clinic?.Name ?? string.Empty,
                AvailableSlots = slots
                    .Select(s => s.ToString("HH:mm"))
                    .ToList()
            });
        }

        return Ok(result);
    }
}