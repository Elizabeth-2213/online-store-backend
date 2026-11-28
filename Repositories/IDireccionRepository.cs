using online_store_backend.Models;

namespace online_store_backend.Repositories;

public interface IDireccionRepository
{
    Task<List<Direccion>> ListarAsync(int usuarioId, CancellationToken cancellationToken);
    Task<Direccion?> ObtenerAsync(int usuarioId, int id, CancellationToken cancellationToken);
    Task<Direccion?> ObtenerPrimeraAsync(int usuarioId, CancellationToken cancellationToken);
    Task DesmarcarPredeterminadaAsync(int usuarioId, CancellationToken cancellationToken);
    void Agregar(Direccion direccion);
    Task EliminarAsync(Direccion direccion, CancellationToken cancellationToken);
    Task<T> GuardarCambioAsync<T>(
        int usuarioId, T sinUsuario, Func<Task<T>> cambio, CancellationToken cancellationToken);
}
