
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VetClinic.Core.Entities;
using VetClinic.Core.Interfaces;
using VetClinic.Web.Models.Account;

namespace VetClinic.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IUnitOfWork _unitOfWork;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _unitOfWork = unitOfWork;
    }

    // GET: /Account/Login
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewData["ReturnUrl"] = returnUrl;

        return View();
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel model,
        string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        // E-posta adresine göre kullanıcıyı bul.
        var user = await _userManager.FindByEmailAsync(model.Email);

        // Kullanıcı bulunamazsa veya şifre yanlışsa giriş başarısız.
        if (user == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "E-posta veya şifre hatalı.");

            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            // Kullanıcıyı yalnızca yerel adreslere yönlendir.
            if (!string.IsNullOrEmpty(returnUrl) &&
                Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            // Admin rolündeki kullanıcı.
            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return RedirectToAction(
                    "Index",
                    "Dashboard",
                    new { area = "Admin" });
            }

            // Veteriner rolündeki kullanıcı.
            if (await _userManager.IsInRoleAsync(user, "Veterinarian"))
            {
                return RedirectToAction(
                    "Index",
                    "Appointment",
                    new { area = "Veterinarian" });
            }

            // Member rolündeki kullanıcı.
            if (await _userManager.IsInRoleAsync(user, "Member"))
            {
                return RedirectToAction(
                    "Index",
                    "Pet",
                    new { area = "Member" });
            }
        }

        ModelState.AddModelError(
            string.Empty,
            "E-posta veya şifre hatalı.");

        return View(model);
    }

    // GET: /Account/Register
    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Pet", new { area = "Member" });

        return View();
    }

    // POST: /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        // Aynı e-posta adresiyle daha önce kayıt yapılmış mı?
        var existingUser =
            await _userManager.FindByEmailAsync(model.Email);

        if (existingUser != null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Bu e-posta adresi zaten kayıtlı.");

            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };

        // Kullanıcı, rol ve Owner kayıtlarını tek transaction
        // içerisinde oluşturuyoruz.
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            // Identity üzerinden kullanıcı oluştur.
            var createResult =
                await _userManager.CreateAsync(user, model.Password);

            if (!createResult.Succeeded)
            {
                await _unitOfWork.RollbackAsync();

                foreach (var error in createResult.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }

            // Yeni kullanıcıya Member rolünü ata.
            var roleResult =
                await _userManager.AddToRoleAsync(user, "Member");

            if (!roleResult.Succeeded)
            {
                await _unitOfWork.RollbackAsync();

                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                return View(model);
            }

            // Kullanıcıya ait Owner profilini oluştur.
            var owner = new Owner
            {
                UserId = user.Id,
                Address = model.Address
            };

            await _unitOfWork.Owners.AddAsync(owner);

            // Veritabanındaki değişiklikleri kaydet.
            await _unitOfWork.SaveChangesAsync();

            // İşlemleri kalıcı hâle getir.
            await _unitOfWork.CommitAsync();
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }

        // Kayıt tamamlandıktan sonra otomatik giriş yap.
        await _signInManager.SignInAsync(
            user,
            isPersistent: false);

        TempData["Success"] = "Kayıt başarılı! Hoş geldiniz.";

        return RedirectToAction("Index", "Home");
    }

    // POST: /Account/Logout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return RedirectToAction("Index", "Home");
    }

    // GET: /Account/AccessDenied
    [HttpGet]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
