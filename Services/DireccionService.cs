using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services;

public class DireccionService(IDireccionRepository repository) : IDireccionService
{
    public Task<List<Direccion>> ListarAsync(int usuarioId, CancellationToken cancellationToken) =>
        repository.ListarAsync(usuarioId, cancellationToken);

    public Task<Direccion?> ObtenerAsync(int usuarioId, int id, CancellationToken cancellationToken) =>
        repository.ObtenerAsync(usuarioId, id, cancellationToken);

    public Task<Direccion?> CrearAsync(int usuarioId, DireccionSolicitud solicitud, CancellationToken cancellationToken) =>
        repository.GuardarCambioAsync<Direccion?>(usuarioId, null, async () =>
        {
            var direccion = new Direccion { UsuarioId = usuarioId };
            AplicarCampos(direccion, solicitud);

            if (solicitud.Predeterminada)
            {
                await repository.DesmarcarPredeterminadaAsync(usuarioId, cancellationToken);
                direccion.Predeterminada = true;
            }
            else
            {
                direccion.Predeterminada = await repository.ObtenerPrimeraAsync(usuarioId, cancellationToken) is null;
            }

            repository.Agregar(direccion);
            return direccion;
        }, cancellationToken);

    public Task<bool> ActualizarAsync(
        int usuarioId, int id, DireccionSolicitud solicitud, CancellationToken cancellationToken) =>
        repository.GuardarCambioAsync(usuarioId, false, async () =>
        {
            var direccion = await repository.ObtenerAsync(usuarioId, id, cancellationToken);
            if (direccion is null)
                return false;

            if (solicitud.Predeterminada && !direccion.Predeterminada)
            {
                await repository.DesmarcarPredeterminadaAsync(usuarioId, cancellationToken);
                direccion.Predeterminada = true;
            }

            AplicarCampos(direccion, solicitud);
            return true;
        }, cancellationToken);

    public Task<bool> EliminarAsync(int usuarioId, int id, CancellationToken cancellationToken) =>
        repository.GuardarCambioAsync(usuarioId, false, async () =>
        {
            var direccion = await repository.ObtenerAsync(usuarioId, id, cancellationToken);
            if (direccion is null)
                return false;

            await repository.EliminarAsync(direccion, cancellationToken);
            if (direccion.Predeterminada)
            {
                var siguiente = await repository.ObtenerPrimeraAsync(usuarioId, cancellationToken);
                if (siguiente is not null)
                    siguiente.Predeterminada = true;
            }

            return true;
        }, cancellationToken);

    private static void AplicarCampos(Direccion direccion, DireccionSolicitud solicitud)
    {
        direccion.Alias = solicitud.Alias?.Trim() ?? string.Empty;
        direccion.Calle = solicitud.Calle.Trim();
        direccion.NumeroExterior = solicitud.NumeroExterior.Trim();
        direccion.NumeroInterior = solicitud.NumeroInterior?.Trim() ?? string.Empty;
        direccion.Colonia = solicitud.Colonia.Trim();
        direccion.Ciudad = solicitud.Ciudad.Trim();
        direccion.Estado = solicitud.Estado.Trim();
        direccion.CodigoPostal = solicitud.CodigoPostal.Trim();
        direccion.Referencias = solicitud.Referencias?.Trim() ?? string.Empty;
    }
}
