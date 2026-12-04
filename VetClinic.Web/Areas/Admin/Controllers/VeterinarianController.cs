using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class VeterinarianController : Controller
{
    private readonly IVeterinarianService _veterinarianService;
    private readonly IClinicService _clinicService;
    private readonly ISpecializationService _specializationService;
    private readonly IServiceService _serviceService;

    public VeterinarianController(
        IVeterinarianService veterinarianService,
        IClinicService clinicService,
        ISpecializationService specializationService,
        IServiceService serviceService)
    {
        _veterinarianService = veterinarianService;
        _clinicService = clinicService;
        _specializationService = specializationService;
        _serviceService = serviceService;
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
        return View();
    }

    // POST: /Admin/Veterinarian/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        Veterinarian veterinarian,
        int[] specializationIds,
        int[] serviceIds)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Clinics = await _clinicService.GetAllActiveAsync();
            ViewBag.Specializations = await _specializationService.GetAllActiveAsync();
            ViewBag.Services = await _serviceService.GetAllActiveAsync();
            return View(veterinarian);
        }

        try
        {
            await _veterinarianService.CreateAsync(
                veterinarian, specializationIds, serviceIds);
            TempData["Success"] = "Veteriner başarıyla oluşturuldu.";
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
        Veterinarian veterinarian,
        int[] specializationIds,
        int[] serviceIds)
    {
        if (id != veterinarian.Id)
            return BadRequest();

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