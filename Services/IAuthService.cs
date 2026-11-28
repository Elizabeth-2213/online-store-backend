using online_store_backend.DTOs;

namespace online_store_backend.Services;

public interface IAuthService
{
    Task<UsuarioSesionDto?> RegistrarAsync(RegistroDto solicitud, CancellationToken cancellationToken);
    Task<SesionDto?> IniciarSesionAsync(LoginDto solicitud, CancellationToken cancellationToken);
}
