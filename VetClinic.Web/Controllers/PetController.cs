using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Controllers;

[Authorize(Roles = "Member")]
public class PetController : Controller
{
    private readonly IPetService _petService;
    private readonly IOwnerService _ownerService;

    public PetController(
        IPetService petService,
        IOwnerService ownerService)
    {
        _petService = petService;
        _ownerService = ownerService;
    }

    private string UserId =>
        User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
        ?? string.Empty;

    // GET: /Pet
    public async Task<IActionResult> Index()
    {
        var owner = await _ownerService.GetByUserIdAsync(UserId);
        if (owner == null)
        {
            TempData["Error"] = "Hayvan sahibi profili bulunamadı.";
            return RedirectToAction("Index", "Home");
        }

        var pets = await _petService.GetByOwnerIdAsync(owner.Id);
        return View(pets);
    }

    // GET: /Pet/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var pet = await _petService.GetWithVaccinesAsync(id);
        if (pet == null)
        {
            TempData["Error"] = "Hayvan bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var owner = await _ownerService.GetByUserIdAsync(UserId);
        if (owner == null || pet.OwnerId != owner.Id)
        {
            TempData["Error"] = "Bu hayvana erişim yetkiniz yok.";
            return RedirectToAction(nameof(Index));
        }

        return View(pet);
    }

    // GET: /Pet/Create
    public IActionResult Create()
    {
        return View(new Pet());
    }

    // POST: /Pet/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Pet pet)
    {
        // Formdan gönderilmeyen navigation property:
        ModelState.Remove("Owner");

        if (!ModelState.IsValid)
            return View(pet);

        try
        {
            await _petService.CreateAsync(pet, UserId);
            TempData["Success"] = "Hayvan başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(pet);
        }
    }

    // GET: /Pet/Edit/{id}
    public async Task<IActionResult> Edit(int id)
    {
        var pet = await _petService.GetByIdAsync(id);
        if (pet == null)
        {
            TempData["Error"] = "Hayvan bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        var owner = await _ownerService.GetByUserIdAsync(UserId);
        if (owner == null || pet.OwnerId != owner.Id)
        {
            TempData["Error"] = "Bu hayvana erişim yetkiniz yok.";
            return RedirectToAction(nameof(Index));
        }

        return View(pet);
    }

    // POST: /Pet/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Pet pet)
    {
        if (id != pet.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(pet);

        try
        {
            await _petService.UpdateAsync(pet, UserId);
            TempData["Success"] = "Hayvan bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (UnauthorizedAccessException)
        {
            TempData["Error"] = "Bu hayvana erişim yetkiniz yok.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(pet);
        }
    }

    // POST: /Pet/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _petService.DeleteAsync(id, UserId);
            TempData["Success"] = "Hayvan başarıyla pasife alındı.";
        }
        catch (UnauthorizedAccessException)
        {
            TempData["Error"] = "Bu hayvana erişim yetkiniz yok.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}