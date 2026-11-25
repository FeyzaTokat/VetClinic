namespace VetClinic.Core.Entities;

public class VeterinarianService
{
    public int Id { get; set; }
    public int VeterinarianId { get; set; }
    public int ServiceId { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigasyon Özellikleri
    public Veterinarian Veterinarian { get; set; } = null!;
    public Service Service { get; set; } = null!;
}