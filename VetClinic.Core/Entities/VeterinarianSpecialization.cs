namespace VetClinic.Core.Entities;

public class VeterinarianSpecialization
{
    public int VeterinarianId { get; set; }
    public int SpecializationId { get; set; }

    // Navigasyon Özellikleri
    public Veterinarian Veterinarian { get; set; } = null!;
    public Specialization Specialization { get; set; } = null!;
}