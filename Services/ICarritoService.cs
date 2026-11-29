using online_store_backend.DTOs;

namespace online_store_backend.Services;

public interface ICarritoService
{
    Task<CarritoDto?> ConsultarAsync(int usuarioId, CancellationToken cancellationToken);
    Task<ResultadoCambioCarrito> AgregarAsync(
        int usuarioId, AgregarCarritoDto solicitud, CancellationToken cancellationToken);
    Task<ResultadoCambioCarrito> ActualizarAsync(
        int usuarioId, int productoId, CantidadCarritoDto solicitud, CancellationToken cancellationToken);
    Task<ResultadoCambioCarrito> EliminarAsync(int usuarioId, int productoId, CancellationToken cancellationToken);
}

public enum ResultadoCambioCarrito
{
    Correcto,
    UsuarioInactivo,
    ProductoNoEncontrado,
    ProductoNoDisponible,
    ProductoFueraDelCarrito,
    StockInsuficiente
}
