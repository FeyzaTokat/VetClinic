using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SpecializationController : Controller
{
    private readonly ISpecializationService _specializationService;

    public SpecializationController(ISpecializationService specializationService)
    {
        _specializationService = specializationService;
    }

    // GET: /Admin/Specialization
    public async Task<IActionResult> Index()
    {
        var specializations = await _specializationService.GetAllAsync();
        return View(specializations);
    }

    // GET: /Admin/Specialization/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var specialization = await _specializationService.GetByIdAsync(id);
        if (specialization == null)
        {
            TempData["Error"] = "Uzmanlık alanı bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(specialization);
    }

    // GET: /Admin/Specialization/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Admin/Specialization/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Specialization specialization)
    {
        if (!ModelState.IsValid)
            return View(specialization);

        try
        {
            await _specializationService.CreateAsync(specialization);
            TempData["Success"] = "Uzmanlık alanı başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(specialization);
        }
    }

    // GET: /Admin/Specialization/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var specialization = await _specializationService.GetByIdAsync(id);
        if (specialization == null)
        {
            TempData["Error"] = "Uzmanlık alanı bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(specialization);
    }

    // POST: /Admin/Specialization/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Specialization specialization)
    {
        if (id != specialization.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(specialization);

        try
        {
            await _specializationService.UpdateAsync(specialization);
            TempData["Success"] = "Uzmanlık alanı başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(specialization);
        }
    }

    // POST: /Admin/Specialization/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _specializationService.DeleteAsync(id);
            TempData["Success"] = "Uzmanlık alanı başarıyla pasife alındı.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}