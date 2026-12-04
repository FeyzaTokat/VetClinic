using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Services.Interfaces;

namespace VetClinic.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class ServiceController : Controller
{
    private readonly IServiceService _serviceService;

    public ServiceController(IServiceService serviceService)
    {
        _serviceService = serviceService;
    }

    // GET: /Admin/Service
    public async Task<IActionResult> Index()
    {
        var services = await _serviceService.GetAllAsync();
        return View(services);
    }

    // GET: /Admin/Service/Details/{id}
    public async Task<IActionResult> Details(int id)
    {
        var service = await _serviceService.GetByIdAsync(id);
        if (service == null)
        {
            TempData["Error"] = "Hizmet bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(service);
    }

    // GET: /Admin/Service/Create
    public IActionResult Create()
    {
        return View(new Service { IsActive = true });
    }

    // POST: /Admin/Service/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Service service)
    {
        if (!ModelState.IsValid)
            return View(service);

        try
        {
            await _serviceService.CreateAsync(service);
            TempData["Success"] = "Hizmet başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(service);
        }
    }

    // GET: /Admin/Service/Edit/{id}
    public async Task<IActionResult> Edit(int id)
    {
        var service = await _serviceService.GetByIdAsync(id);
        if (service == null)
        {
            TempData["Error"] = "Hizmet bulunamadı.";
            return RedirectToAction(nameof(Index));
        }
        return View(service);
    }

    // POST: /Admin/Service/Edit/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Service service)
    {
        if (id != service.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(service);

        try
        {
            await _serviceService.UpdateAsync(service);
            TempData["Success"] = "Hizmet başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(service);
        }
    }

    // POST: /Admin/Service/Delete/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _serviceService.DeleteAsync(id);
            TempData["Success"] = "Hizmet başarıyla pasife alındı.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}