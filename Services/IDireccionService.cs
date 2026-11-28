using online_store_backend.DTOs;
using online_store_backend.Models;

namespace online_store_backend.Services;

public interface IDireccionService
{
    Task<List<Direccion>> ListarAsync(int usuarioId, CancellationToken cancellationToken);
    Task<Direccion?> ObtenerAsync(int usuarioId, int id, CancellationToken cancellationToken);
    Task<Direccion?> CrearAsync(int usuarioId, DireccionSolicitud solicitud, CancellationToken cancellationToken);
    Task<bool> ActualizarAsync(int usuarioId, int id, DireccionSolicitud solicitud, CancellationToken cancellationToken);
    Task<bool> EliminarAsync(int usuarioId, int id, CancellationToken cancellationToken);
}
