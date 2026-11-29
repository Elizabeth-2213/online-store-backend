using online_store_backend.DTOs;

namespace online_store_backend.Services;

public interface IAuthService
{
    Task<UsuarioSesionDto?> PerfilAsync(int id, CancellationToken ct);
    Task<(UsuarioSesionDto? Perfil, bool Duplicado)> EditarPerfilAsync(
        int id, PerfilSolicitud solicitud, CancellationToken ct);
    Task<UsuarioSesionDto?> RegistrarAsync(RegistroDto solicitud, CancellationToken cancellationToken);
    Task<SesionDto?> IniciarSesionAsync(LoginDto solicitud, CancellationToken cancellationToken);
}
