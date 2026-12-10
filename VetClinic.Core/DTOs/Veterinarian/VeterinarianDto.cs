namespace VetClinic.Core.DTOs.Veterinarian;

public class VeterinarianDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string ClinicName { get; set; } = string.Empty;
    public int ClinicId { get; set; }
    public List<string> Specializations { get; set; } = new();
    public List<string> Services { get; set; } = new();
    public bool IsActive { get; set; }
}