using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VetClinic.Core.Entities;
using VetClinic.Infrastructure.Data;
using VetClinic.Core.Interfaces;
using VetClinic.Services.Interfaces;
using VetClinic.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// DbContext
builder.Services.AddDbContext<VetClinicDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // E-posta adresi benzersiz olmalı.
    options.User.RequireUniqueEmail = true;

    if (builder.Environment.IsDevelopment())
    {
        // Geliştirme ortamı — "sau" şifresine izin ver
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 3;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
    }
    else
    {
        // Yayın ortamı — güçlü şifre zorunlu
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
    }
})
.AddEntityFrameworkStores<VetClinicDbContext>()
.AddDefaultTokenProviders();

// Identity giriş ve erişim reddedildi yönlendirmeleri
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});


// UnitOfWork ve Repository kayıtları
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// MVC
builder.Services.AddControllersWithViews();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Yalnızca REST API uçlarını göster.
    options.DocInclusionPredicate((_, apiDescription) =>
        apiDescription.RelativePath?.StartsWith("api/") == true);
});

// İş mantığı katmanı (Service) kayıtları
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IOwnerService, OwnerService>();

// Entity ve Service sınıflarının isimleri çakıştığı için
// VeterinarianService sınıfının tam ad alanı belirtilmiştir.
builder.Services.AddScoped<
    IVeterinarianService,
    VetClinic.Services.Implementations.VeterinarianService>();

builder.Services.AddScoped<IPetService, PetService>();
builder.Services.AddScoped<IServiceService, ServiceService>();
builder.Services.AddScoped<ISpecializationService, SpecializationService>();
builder.Services.AddScoped<IWorkingHoursService, WorkingHoursService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IVaccineRecordService, VaccineRecordService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();

// Önce Authentication, sonra Authorization
app.UseAuthentication();
app.UseAuthorization();

// Attribute route ile tanımlanan API Controller adresleri
app.MapControllers();

// Area route: Admin ve Veterinarian alanları
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

// Varsayılan MVC route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed Data
using (var scope = app.Services.CreateScope())
{
    try
    {
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<VetClinicDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var configuration = services.GetRequiredService<IConfiguration>();
        await SeedData.InitializeAsync(context, userManager, roleManager, configuration);
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Seed data oluşturulurken hata oluştu.");
        throw;
    }
}

app.Run();