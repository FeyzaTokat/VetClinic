namespace VetClinic.Core.DTOs.Veterinarian;

public class AvailableVeterinarianDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string ClinicName { get; set; } = string.Empty;
    public List<string> AvailableSlots { get; set; } = new();
}