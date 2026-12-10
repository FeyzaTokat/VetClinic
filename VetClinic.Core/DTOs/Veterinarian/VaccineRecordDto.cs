namespace VetClinic.Core.DTOs.Vaccine;

public class VaccineRecordDto
{
    public int Id { get; set; }
    public int PetId { get; set; }
    public string PetName { get; set; } = string.Empty;
    public string VaccineName { get; set; } = string.Empty;
    public DateOnly AdministeredDate { get; set; }
    public DateOnly? NextDoseDate { get; set; }
    public string? Notes { get; set; }
    public bool IsUpcoming { get; set; }
    public bool IsOverdue { get; set; }
}