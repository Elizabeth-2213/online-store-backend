using online_store_backend.DTOs;
using online_store_backend.Models;

namespace online_store_backend.Repositories;

public interface ICarritoRepository
{
    Task<CarritoDto?> ConsultarAsync(int usuarioId, CancellationToken cancellationToken);
    Task<bool> ExisteUsuarioActivoAsync(int usuarioId, CancellationToken cancellationToken);
    Task<Carrito?> CargarParaCambioAsync(int usuarioId, int productoId, CancellationToken cancellationToken);
    Task<Producto?> BuscarProductoAsync(int productoId, CancellationToken cancellationToken);
    void Agregar(Carrito carrito);
    void Quitar(DetalleCarrito detalle);
    Task<T> GuardarCambioAsync<T>(
        int usuarioId, T sinUsuario, Func<Task<T>> cambio, CancellationToken cancellationToken);
}
