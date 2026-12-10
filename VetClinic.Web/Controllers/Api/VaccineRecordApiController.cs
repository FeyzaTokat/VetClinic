using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.DTOs.Vaccine;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Controllers.Api;

[ApiController]
[Route("api/pets")]
[Authorize(Roles = "Member")]
public class VaccineRecordApiController : ControllerBase
{
    private readonly IVaccineRecordService _vaccineRecordService;
    private readonly IPetService _petService;
    private readonly IOwnerService _ownerService;

    public VaccineRecordApiController(
        IVaccineRecordService vaccineRecordService,
        IPetService petService,
        IOwnerService ownerService)
    {
        _vaccineRecordService = vaccineRecordService;
        _petService = petService;
        _ownerService = ownerService;
    }

    // GET: /api/pets/{id}/vaccines
    [HttpGet("{id}/vaccines")]
    public async Task<IActionResult> GetVaccines(int id)
    {
        var userId = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? string.Empty;

        var pet = await _petService.GetByIdAsync(id);
        if (pet == null)
            return NotFound("Hayvan bulunamadı.");

        var owner = await _ownerService.GetByUserIdAsync(userId);
        if (owner == null || pet.OwnerId != owner.Id)
            return Forbid();

        var vaccines = await _vaccineRecordService.GetByPetIdAsync(id, userId);
        var today = DateOnly.FromDateTime(DateTime.Today);

        var result = vaccines.Select(v => new VaccineRecordDto
        {
            Id = v.Id,
            PetId = v.PetId,
            PetName = pet.Name,
            VaccineName = v.VaccineName,
            AdministeredDate = v.AdministeredDate,
            NextDoseDate = v.NextDoseDate,
            Notes = v.Notes,
            IsUpcoming = v.NextDoseDate.HasValue &&
                         v.NextDoseDate > today &&
                         v.NextDoseDate <= today.AddDays(30),
            IsOverdue = v.NextDoseDate.HasValue &&
                        v.NextDoseDate <= today
        });

        return Ok(result);
    }
}