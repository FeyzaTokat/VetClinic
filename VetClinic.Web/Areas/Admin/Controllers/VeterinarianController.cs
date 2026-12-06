using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Services.Interfaces;
using VetClinic.Web.Models.Veterinarian;

namespace VetClinic.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class VeterinarianController : Controller
{
    private readonly IVeterinarianService _veterinarianService;
    private readonly IClinicService _clinicService;
    private readonly ISpecializationService _specializationService;
    private readonly IServiceService _serviceService;
    private readonly UserManager<ApplicationUser> _userManager;

    public VeterinarianController(
        IVeterinarianService veterinarianService,
        IClinicService clinicService,
        ISpecializationService specializationService,
        IServiceService serviceService,
        UserManager<ApplicationUser> userManager)
    {
        _veterinarianService = veterinarianService;
        _clinicService = clinicService;
        _specializationService = specializationService;
        _serviceService = serviceService;
        _userManager = userManager;
    }

    // GET: /Admin/Veterinarian
    public async Task<IActionResult> Index()
    {
        var veterinarians = await _veterinarianService.GetAllAsync();
        return View(veterinarians);
    }

    // GET: /Admin/Veterinarian/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var veterinarian = await _veterinarianService.GetWithDetailsAsync(id);
        if (veterinarian == null)
        {
            TempData["Error"] = "Veteriner bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(veterinarian);
    }

    // GET: /Admin/Veterinarian/Create
    public async Task<IActionResult> Create()
    {
        ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
        ViewBag.Specializations = await _specializationService.GetAllActiveAsync();
        ViewBag.Services = await _serviceService.GetAllActiveAsync();
        return View(new CreateVeterinarianViewModel());
    }

    // POST: /Admin/Veterinarian/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CreateVeterinarianViewModel model,
        int[] specializationIds,
        int[] serviceIds)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
            ViewBag.Specializations = await _specializationService.GetAllActiveAsync();
            ViewBag.Services = await _serviceService.GetAllActiveAsync();
            return View(model);
        }

        // 1. Identity kullanıcısı oluştur
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
            ViewBag.Specializations = await _specializationService.GetAllActiveAsync();
            ViewBag.Services = await _serviceService.GetAllActiveAsync();
            return View(model);
        }

        // 2. Veterinarian rolü ata
        var roleResult = await _userManager.AddToRoleAsync(user, "Veterinarian");
        if (!roleResult.Succeeded)
        {
            // Kullanıcı oluşturuldu ama rol atanamadı → kullanıcıyı sil
            await _userManager.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, "Rol ataması başarısız oldu.");

            ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
            ViewBag.Specializations = await _specializationService.GetAllActiveAsync();
            ViewBag.Services = await _serviceService.GetAllActiveAsync();
            return View(model);
        }

        // 3. Veterinarian kaydı oluştur
        try
        {
            var veterinarian = new VetClinic.Core.Entities.Veterinarian
            {
                UserId = user.Id,
                ClinicId = model.ClinicId,
                Bio = model.Bio,
                IsActive = true
            };

            await _veterinarianService.CreateAsync(
                veterinarian, specializationIds, serviceIds);

            TempData["Success"] = "Veteriner başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            // Veterinarian kaydı başarısız → Identity kullanıcısını temizle
            await _userManager.DeleteAsync(user);
            ModelState.AddModelError(string.Empty, ex.Message);

            ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
            ViewBag.Specializations = await _specializationService.GetAllActiveAsync();
            ViewBag.Services = await _serviceService.GetAllActiveAsync();
            return View(model);
        }
    }

    // GET: /Admin/Veterinarian/Edit/{id}
    public async Task<IActionResult> Edit(int id)
    {
        var veterinarian = await _veterinarianService.GetWithDetailsAsync(id);
        if (veterinarian == null)
        {
            TempData["Error"] = "Veteriner bulunamadı.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
        ViewBag.Specializations = await _specializationService.GetAllActiveAsync();
        ViewBag.Services = await _serviceService.GetAllActiveAsync();
        return View(veterinarian);
    }

    // POST: /Admin/Veterinarian/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        VetClinic.Core.Entities.Veterinarian veterinarian,
        int[] specializationIds,
        int[] serviceIds)
    {
        if (id != veterinarian.Id)
            return BadRequest();

        // Formdan gönderilmeyen navigasyon özelliklerini doğrulama dışı bırakıldı.
        ModelState.Remove("User");
        ModelState.Remove("Clinic");

        if (!ModelState.IsValid)
        {
            ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
            ViewBag.Specializations = await _specializationService.GetAllActiveAsync();
            ViewBag.Services = await _serviceService.GetAllActiveAsync();
            return View(veterinarian);
        }

        try
        {
            await _veterinarianService.UpdateAsync(
                veterinarian, specializationIds, serviceIds);
            TempData["Success"] = "Veteriner başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
            ViewBag.Specializations = await _specializationService.GetAllActiveAsync();
            ViewBag.Services = await _serviceService.GetAllActiveAsync();
            return View(veterinarian);
        }
    }

    // POST: /Admin/Veterinarian/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _veterinarianService.DeleteAsync(id);
            TempData["Success"] = "Veteriner başarıyla pasife alındı.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}