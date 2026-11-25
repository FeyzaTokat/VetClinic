using VetClinic.Core.Enums;

namespace VetClinic.Core.Entities;

public class Clinic
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }

    // Klinik çalışma saatleri ve açık olduğu günler
    public TimeOnly OpeningTime { get; set; }
    public TimeOnly ClosingTime { get; set; }
    public WorkingDay WorkingDays { get; set; }

    public bool IsActive { get; set; } = true;

    // Navigasyon Özellikleri
    public ICollection<Veterinarian> Veterinarians { get; set; }
        = new List<Veterinarian>();
    public ICollection<Appointment> Appointments { get; set; }
        = new List<Appointment>();
}