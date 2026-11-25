namespace VetClinic.Core.Entities;

public class Specialization
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // Navigasyon Özellikleri
    public ICollection<VeterinarianSpecialization> VeterinarianSpecializations { get; set; }
        = new List<VeterinarianSpecialization>();
}