using System.ComponentModel.DataAnnotations;

namespace online_store_backend.DTOs;

public class RegistroDto
{
    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Apellidos { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(40)]
    [RegularExpression(@"^(?=.*\d)[\d+(). -]+$", ErrorMessage = "Escribe un número de teléfono válido.")]
    public string Telefono { get; set; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}
