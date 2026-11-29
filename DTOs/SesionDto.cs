using online_store_backend.Models;

namespace online_store_backend.DTOs;

public record UsuarioSesionDto(int Id, string Nombre, string Apellidos, string Email, string Telefono, string Rol)
{
    public static UsuarioSesionDto Desde(Usuario usuario) =>
        new(usuario.Id, usuario.Nombre, usuario.Apellidos, usuario.Correo, usuario.Telefono, usuario.Rol);
}

public record SesionDto(string Token, UsuarioSesionDto Usuario);
