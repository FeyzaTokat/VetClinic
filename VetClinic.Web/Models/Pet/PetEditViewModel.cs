using System.ComponentModel.DataAnnotations;

namespace VetClinic.Web.Models.Pet;

public class PetEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hayvan adı zorunludur.")]
    [StringLength(100, ErrorMessage = "Hayvan adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hayvan türü zorunludur.")]
    [StringLength(50, ErrorMessage = "Tür en fazla 50 karakter olabilir.")]
    public string Species { get; set; } = string.Empty;

    [StringLength(80, ErrorMessage = "Irk en fazla 80 karakter olabilir.")]
    public string? Breed { get; set; }

    public DateOnly? BirthDate { get; set; }

    [Range(0.01, 500, ErrorMessage = "Kilo 0.01 ile 500 arasında olmalıdır.")]
    public decimal? Weight { get; set; }

    [StringLength(500, ErrorMessage = "Fotoğraf yolu en fazla 500 karakter olabilir.")]
    public string? PhotoUrl { get; set; }
}