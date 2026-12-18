using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Areas.Member.Controllers;

[Area("Member")]
[Authorize(Roles = "Member")]
public class VaccineRecordController : Controller
{
    private readonly IVaccineRecordService _vaccineRecordService;
    private readonly IPetService _petService;
    private readonly IOwnerService _ownerService;

    public VaccineRecordController(
        IVaccineRecordService vaccineRecordService,
        IPetService petService,
        IOwnerService ownerService)
    {
        _vaccineRecordService = vaccineRecordService;
        _petService = petService;
        _ownerService = ownerService;
    }

    private string UserId =>
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        ?? string.Empty;

    // GET: /Member/VaccineRecord/Index/{petId}
    public async Task<IActionResult> Index(int petId)
    {
        var pet = await _petService.GetByIdAsync(petId);
        if (pet == null)
        {
            TempData["Error"] = "Hayvan bulunamadı.";
            return RedirectToAction("Index", "Pet");
        }

        var owner = await _ownerService.GetByUserIdAsync(UserId);
        if (owner == null || pet.OwnerId != owner.Id)
        {
            TempData["Error"] = "Bu hayvana erişim yetkiniz yok.";
            return RedirectToAction("Index", "Pet");
        }

        var vaccines = await _vaccineRecordService.GetByPetIdAsync(petId, UserId);
        ViewBag.Pet = pet;
        return View(vaccines);
    }

    // GET: /Member/VaccineRecord/Create/{petId}
    public async Task<IActionResult> Create(int petId)
    {
        var pet = await _petService.GetByIdAsync(petId);
        if (pet == null)
        {
            TempData["Error"] = "Hayvan bulunamadı.";
            return RedirectToAction("Index", "Pet");
        }

        var owner = await _ownerService.GetByUserIdAsync(UserId);
        if (owner == null || pet.OwnerId != owner.Id)
        {
            TempData["Error"] = "Bu hayvana erişim yetkiniz yok.";
            return RedirectToAction("Index", "Pet");
        }

        ViewBag.Pet = pet;
        return View(new VaccineRecord
        {
            PetId = petId,
            AdministeredDate = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    // POST: /Member/VaccineRecord/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VaccineRecord vaccineRecord)
    {
        ModelState.Remove("Pet");

        if (!ModelState.IsValid)
        {
            var pet = await _petService.GetByIdAsync(vaccineRecord.PetId);
            ViewBag.Pet = pet;
            return View(vaccineRecord);
        }

        try
        {
            await _vaccineRecordService.CreateAsync(vaccineRecord, UserId);
            TempData["Success"] = "Aşı kaydı başarıyla eklendi.";
            return RedirectToAction(nameof(Index), new { petId = vaccineRecord.PetId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var pet = await _petService.GetByIdAsync(vaccineRecord.PetId);
            ViewBag.Pet = pet;
            return View(vaccineRecord);
        }
    }

    // GET: /Member/VaccineRecord/Edit/{id}
    public async Task<IActionResult> Edit(int id)
    {
        var record = await _vaccineRecordService.GetByIdAsync(id, UserId);
        if (record == null)
        {
            TempData["Error"] = "Aşı kaydı bulunamadı.";
            return RedirectToAction("Index", "Pet");
        }

        ViewBag.Pet = record.Pet;
        return View(record);
    }

    // POST: /Member/VaccineRecord/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VaccineRecord vaccineRecord)
    {
        if (id != vaccineRecord.Id)
            return BadRequest();

        ModelState.Remove("Pet");

        if (!ModelState.IsValid)
        {
            var pet = await _petService.GetByIdAsync(vaccineRecord.PetId);
            ViewBag.Pet = pet;
            return View(vaccineRecord);
        }

        try
        {
            await _vaccineRecordService.UpdateAsync(vaccineRecord, UserId);
            TempData["Success"] = "Aşı kaydı güncellendi.";
            return RedirectToAction(nameof(Index),
                new { petId = vaccineRecord.PetId });
        }
        catch (UnauthorizedAccessException)
        {
            TempData["Error"] = "Bu kayda erişim yetkiniz yok.";
            return RedirectToAction("Index", "Pet");
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var pet = await _petService.GetByIdAsync(vaccineRecord.PetId);
            ViewBag.Pet = pet;
            return View(vaccineRecord);
        }
    }
}