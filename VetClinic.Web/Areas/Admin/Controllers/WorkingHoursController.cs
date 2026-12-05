using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class WorkingHoursController : Controller
{
    private readonly IWorkingHoursService _workingHoursService;
    private readonly IVeterinarianService _veterinarianService;

    public WorkingHoursController(
        IWorkingHoursService workingHoursService,
        IVeterinarianService veterinarianService)
    {
        _workingHoursService = workingHoursService;
        _veterinarianService = veterinarianService;
    }

    // GET: /Admin/WorkingHours?veterinarianId={veterinarianId}
    public async Task<IActionResult> Index(int veterinarianId)
    {
        var veterinarian = await _veterinarianService.GetByIdAsync(veterinarianId);
        if (veterinarian == null)
        {
            TempData["Error"] = "Veteriner bulunamadı.";
            return RedirectToAction("Index", "Veterinarian");
        }

        var workingHours = await _workingHoursService
            .GetByVeterinarianIdAsync(veterinarianId);

        ViewBag.Veterinarian = veterinarian;
        return View(workingHours);
    }

    // GET: /Admin/WorkingHours/Create?veterinarianId={veterinarianId}
    public async Task<IActionResult> Create(int veterinarianId)
    {
        var veterinarian = await _veterinarianService.GetByIdAsync(veterinarianId);
        if (veterinarian == null)
        {
            TempData["Error"] = "Veteriner bulunamadı.";
            return RedirectToAction("Index", "Veterinarian");
        }

        ViewBag.Veterinarian = veterinarian;
        return View(new WorkingHours { VeterinarianId = veterinarianId });
    }

    // POST: /Admin/WorkingHours/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WorkingHours workingHours)
    {
        ModelState.Remove("Veterinarian");
        if (!ModelState.IsValid)
        {
            var vet = await _veterinarianService
                .GetByIdAsync(workingHours.VeterinarianId);
            ViewBag.Veterinarian = vet;
            return View(workingHours);
        }

        try
        {
            await _workingHoursService.CreateAsync(workingHours);
            TempData["Success"] = "Çalışma saati başarıyla eklendi.";
            return RedirectToAction(nameof(Index),
                new { veterinarianId = workingHours.VeterinarianId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var vet = await _veterinarianService
                .GetByIdAsync(workingHours.VeterinarianId);
            ViewBag.Veterinarian = vet;
            return View(workingHours);
        }
    }

    // GET: /Admin/WorkingHours/Edit/{id}
    public async Task<IActionResult> Edit(int id)
    {
        var workingHours = await _workingHoursService.GetByIdAsync(id);
        if (workingHours == null)
        {
            TempData["Error"] = "Çalışma saati bulunamadı.";
            return RedirectToAction("Index", "Veterinarian");
        }

        var veterinarian = await _veterinarianService
            .GetByIdAsync(workingHours.VeterinarianId);
        ViewBag.Veterinarian = veterinarian;
        return View(workingHours);
    }

    // POST: /Admin/WorkingHours/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, WorkingHours workingHours)
    {
        if (id != workingHours.Id)
            return BadRequest();

        ModelState.Remove("Veterinarian");

        if (!ModelState.IsValid)
        {
            var vet = await _veterinarianService
                .GetByIdAsync(workingHours.VeterinarianId);
            ViewBag.Veterinarian = vet;
            return View(workingHours);
        }

        try
        {
            await _workingHoursService.UpdateAsync(workingHours);
            TempData["Success"] = "Çalışma saati başarıyla güncellendi.";
            return RedirectToAction(nameof(Index),
                new { veterinarianId = workingHours.VeterinarianId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            var vet = await _veterinarianService
                .GetByIdAsync(workingHours.VeterinarianId);
            ViewBag.Veterinarian = vet;
            return View(workingHours);
        }
    }

    // POST: /Admin/WorkingHours/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int veterinarianId)
    {
        try
        {
            await _workingHoursService.DeleteAsync(id);
            TempData["Success"] = "Çalışma saati başarıyla pasife alındı.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index), new { veterinarianId });
    }
}