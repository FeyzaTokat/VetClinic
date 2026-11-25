namespace VetClinic.Core.Entities;

public class VaccineRecord
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public string VaccineName { get; set; } = string.Empty;
    public DateOnly AdministeredDate { get; set; }
    public DateOnly? NextDoseDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigasyon Özellikleri
    public Pet Pet { get; set; } = null!;
}