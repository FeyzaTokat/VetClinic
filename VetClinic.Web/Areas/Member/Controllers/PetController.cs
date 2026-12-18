using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using VetClinic.Core.Entities;
using VetClinic.Services.Interfaces;
using VetClinic.Web.Models.Pet;

namespace VetClinic.Web.Areas.Member.Controllers;

// Üyenin kendi evcil hayvan kayıtlarını listeleme, ekleme, güncelleme ve pasife alma işlemlerini yönetir.
[Area("Member")]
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

    // Oturum açmış kullanıcının Identity kimliğini okur.
    private string UserId =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? string.Empty;

    // GET: /Member/Pet
    // Giriş yapan üyeye ait aktif hayvanları listeler.
    public async Task<IActionResult> Index()
    {
        var owner = await _ownerService.GetByUserIdAsync(UserId);
        if (owner == null)
        {
            TempData["Error"] = "Hayvan sahibi profili bulunamadı.";
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        var pets = await _petService.GetByOwnerIdAsync(owner.Id);
        return View(pets);
    }

    // GET: /Member/Pet/Details/{id}
    // Hayvanı aşı kayıtlarıyla birlikte getirir ve sahiplik doğrulaması yapar.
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

    // GET: /Member/Pet/Create
    // Yeni hayvan kaydı formu için boş ViewModel döndürür.
    public IActionResult Create()
    {
        return View(new PetCreateViewModel());
    }

    // POST: /Member/Pet/Create
    // Over-posting'i önlemek için ViewModel alır; OwnerId ve IsActive değerlerini güvenli şekilde atar.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PetCreateViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (string.IsNullOrEmpty(UserId))
            return Challenge();

        var pet = new Pet
        {
            Name = model.Name,
            Species = model.Species,
            Breed = model.Breed,
            BirthDate = model.BirthDate,
            Weight = model.Weight,
            PhotoUrl = model.PhotoUrl,
            IsActive = true
        };

        await _petService.CreateAsync(pet, UserId);
        TempData["Success"] = "Yeni hayvan kaydı oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Member/Pet/Edit/{id}
    // Sahiplik kontrolünden geçen kaydı PetEditViewModel'e dönüştürüp düzenleme formuna taşır.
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

        var model = new PetEditViewModel
        {
            Id = pet.Id,
            Name = pet.Name,
            Species = pet.Species,
            Breed = pet.Breed,
            BirthDate = pet.BirthDate,
            Weight = pet.Weight,
            PhotoUrl = pet.PhotoUrl
        };

        return View(model);
    }

    // POST: /Member/Pet/Edit/{id}
    // Güncelleme verilerini ViewModel üzerinden alır; sahiplik ve OwnerId koruması servis katmanında yapılır.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PetEditViewModel model)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var pet = new Pet
            {
                Id = model.Id,
                Name = model.Name,
                Species = model.Species,
                Breed = model.Breed,
                BirthDate = model.BirthDate,
                Weight = model.Weight,
                PhotoUrl = model.PhotoUrl
            };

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
            return View(model);
        }
    }

    // POST: /Member/Pet/Delete/{id}
    // Hayvanı fiziksel olarak silmek yerine pasife alır (soft-delete).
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