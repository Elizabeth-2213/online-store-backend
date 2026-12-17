using System.Text.Json.Serialization;

namespace online_store_backend.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellidos { get; set; } = string.Empty;
    public string Correo { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    [JsonIgnore]
    public string Contrasena { get; set; } = string.Empty;
    [JsonIgnore]
    public string? PasswordHash { get; set; }
    public string Rol { get; set; } = "Cliente";
    public bool Activo { get; set; } = true;
}