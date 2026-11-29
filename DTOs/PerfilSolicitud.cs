using System.ComponentModel.DataAnnotations;

namespace online_store_backend.DTOs;

public record PerfilSolicitud(
    [Required, StringLength(100)] string Nombre,
    [Required, StringLength(100)] string Apellidos,
    [Required, EmailAddress, StringLength(254)] string Email,
    [Required, StringLength(40), RegularExpression(@"^(?=.*\d)[\d+(). -]+$")]
    string Telefono);
