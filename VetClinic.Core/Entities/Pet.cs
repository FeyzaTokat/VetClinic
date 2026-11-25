namespace VetClinic.Core.Entities;

public class Pet
{
    public int Id { get; set; }
    public int OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Species { get; set; } = string.Empty;
    public string? Breed { get; set; }
    public DateOnly? BirthDate { get; set; }
    public decimal? Weight { get; set; }
    public string? PhotoUrl { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigasyon Özellikleri
    public Owner Owner { get; set; } = null!;
    public ICollection<VaccineRecord> VaccineRecords { get; set; }
        = new List<VaccineRecord>();
    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();
}