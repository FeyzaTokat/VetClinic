using Microsoft.AspNetCore.Identity;

namespace VetClinic.Core.Entities;

public class ApplicationUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigasyon Özellikleri
    public Owner? Owner { get; set; }
    public Veterinarian? Veterinarian { get; set; }

    // Computed
    public string FullName => $"{FirstName} {LastName}";
}