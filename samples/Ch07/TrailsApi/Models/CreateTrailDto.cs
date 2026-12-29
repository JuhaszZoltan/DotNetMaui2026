using System.ComponentModel.DataAnnotations;

namespace TrailsApi.Models;

// Új útvonal felvételéhez: nincs benne Id, azt a szerver adja.
public class CreateTrailDto
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [StringLength(60, MinimumLength = 3, ErrorMessage = "A név 3 és 60 karakter közötti lehet.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "A tájegység megadása kötelező.")]
    [StringLength(40, MinimumLength = 2, ErrorMessage = "A tájegység 2 és 40 karakter közötti lehet.")]
    public string Region { get; set; } = string.Empty;

    [Range(0.5, 200, ErrorMessage = "A hossz 0,5 és 200 km között lehet.")]
    public double LengthKm { get; set; }

    public bool IsCircular { get; set; }
}
