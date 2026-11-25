namespace VetClinic.Core.Entities;

public class WorkingHours
{
    public int Id { get; set; }
    public int VeterinarianId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }

    // Aynı gün içerisinde birden fazla çalışma aralığı tanımlanabilir.
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigasyon Özellikleri
    public Veterinarian Veterinarian { get; set; } = null!;
}