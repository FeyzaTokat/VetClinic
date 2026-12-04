using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Core.Enums;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ClinicController : Controller
{
    private readonly IClinicService _clinicService;

    public ClinicController(IClinicService clinicService)
    {
        _clinicService = clinicService;
    }

    // GET: /Admin/Clinic
    public async Task<IActionResult> Index()
    {
        var clinics = await _clinicService.GetAllAsync();
        return View(clinics);
    }

    // GET: /Admin/Clinic/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var clinic = await _clinicService.GetByIdAsync(id);
        if (clinic == null)
        {
            TempData["Error"] = "Klinik bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(clinic);
    }

    // GET: /Admin/Clinic/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Admin/Clinic/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Clinic clinic, int[] workingDays)
    {
        clinic.WorkingDays = (WorkingDay)workingDays
            .Distinct()
            .Aggregate(0, (current, day) => current | day);

        if (!ModelState.IsValid)
            return View(clinic);

        try
        {
            await _clinicService.CreateAsync(clinic);
            TempData["Success"] = "Klinik başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(clinic);
        }
    }

    // GET: /Admin/Clinic/Edit/{id}
    public async Task<IActionResult> Edit(int id)
    {
        var clinic = await _clinicService.GetByIdAsync(id);
        if (clinic == null)
        {
            TempData["Error"] = "Klinik bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(clinic);
    }

    // POST: /Admin/Clinic/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Clinic clinic, int[] workingDays)
    {
        if (id != clinic.Id)
            return BadRequest();
        clinic.WorkingDays = (WorkingDay)workingDays
            .Distinct()
            .Aggregate(0, (current, day) => current | day);
        if (!ModelState.IsValid)
            return View(clinic);

        try
        {
            await _clinicService.UpdateAsync(clinic);
            TempData["Success"] = "Klinik başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(clinic);
        }
    }

    // POST: /Admin/Clinic/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _clinicService.DeleteAsync(id);
            TempData["Success"] = "Klinik başarıyla pasife alındı.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}