using System.ComponentModel.DataAnnotations;

namespace online_store_backend.DTOs;

public class DireccionSolicitud
{
    [StringLength(80)]
    public string? Alias { get; set; }

    [Required, StringLength(150)]
    public string Calle { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string NumeroExterior { get; set; } = string.Empty;

    [StringLength(20)]
    public string? NumeroInterior { get; set; }

    [Required, StringLength(100)]
    public string Colonia { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Ciudad { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Estado { get; set; } = string.Empty;

    [Required, RegularExpression("^[0-9]{5}$", ErrorMessage = "El código postal debe tener cinco dígitos.")]
    public string CodigoPostal { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Referencias { get; set; }

    public bool Predeterminada { get; set; }
}
