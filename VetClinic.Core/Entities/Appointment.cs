using VetClinic.Core.Enums;

namespace VetClinic.Core.Entities;

public class Appointment
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public int VeterinarianId { get; set; }
    public int ServiceId { get; set; }
    public int ClinicId { get; set; }
    public DateTime StartDateTime { get; set; }
    // Randevu oluşturulduğu andaki hizmet fiyatı ve süresi saklanır.
    // Hizmetin fiyatı veya süresi sonradan değişse bile
    // geçmiş randevular etkilenmez.
    public int DurationMinutes { get; set; }         // Snapshot
    public decimal Price { get; set; }               // Snapshot
    public AppointmentStatus Status { get; set; } = AppointmentStatus.Pending;
    public string? ExaminationNote { get; set; }
    public string? RejectionReason { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigasyon Özellikleri
    public Pet Pet { get; set; } = null!;
    public Veterinarian Veterinarian { get; set; } = null!;
    public Service Service { get; set; } = null!;
    public Clinic Clinic { get; set; } = null!;
}