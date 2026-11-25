namespace VetClinic.Core.Entities;

public class Owner
{
    public int Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? Address { get; set; }

    // Navigasyon Özellikleri
    public ApplicationUser User { get; set; } = null!;
    public ICollection<Pet> Pets { get; set; } = new List<Pet>();
}