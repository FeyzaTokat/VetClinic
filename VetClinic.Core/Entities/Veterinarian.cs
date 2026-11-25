namespace VetClinic.Core.Entities;

public class Veterinarian
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int ClinicId { get; set; }
    public string? Bio { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigasyon Özellikleri
    public ApplicationUser User { get; set; } = null!;
    public Clinic Clinic { get; set; } = null!;
    public ICollection<VeterinarianSpecialization> VeterinarianSpecializations { get; set; }
        = new List<VeterinarianSpecialization>();
    public ICollection<VeterinarianService> VeterinarianServices { get; set; }
        = new List<VeterinarianService>();
    public ICollection<WorkingHours> WorkingHours { get; set; }
        = new List<WorkingHours>();
    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();
}