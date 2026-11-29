using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services;

public class CarritoService(ICarritoRepository carritos) : ICarritoService
{
    public async Task<CarritoDto?> ConsultarAsync(int usuarioId, CancellationToken cancellationToken)
    {
        var carrito = await carritos.ConsultarAsync(usuarioId, cancellationToken);
        if (carrito is not null)
            return carrito;

        return await carritos.ExisteUsuarioActivoAsync(usuarioId, cancellationToken)
            ? new CarritoDto(null, [])
            : null;
    }

    public Task<ResultadoCambioCarrito> AgregarAsync(
        int usuarioId, AgregarCarritoDto solicitud, CancellationToken cancellationToken) =>
        GuardarCantidadAsync(usuarioId, solicitud.ProductoId, solicitud.Cantidad, sumar: true, cancellationToken);

    public Task<ResultadoCambioCarrito> ActualizarAsync(
        int usuarioId, int productoId, CantidadCarritoDto solicitud, CancellationToken cancellationToken) =>
        GuardarCantidadAsync(usuarioId, productoId, solicitud.Cantidad, sumar: false, cancellationToken);

    public Task<ResultadoCambioCarrito> EliminarAsync(
        int usuarioId, int productoId, CancellationToken cancellationToken) =>
        carritos.GuardarCambioAsync(usuarioId, ResultadoCambioCarrito.UsuarioInactivo, async () =>
        {
            var carrito = await carritos.CargarParaCambioAsync(usuarioId, productoId, cancellationToken);
            var detalle = carrito?.Detalles.SingleOrDefault();
            if (detalle is null)
                return ResultadoCambioCarrito.ProductoFueraDelCarrito;

            carritos.Quitar(detalle);
            return ResultadoCambioCarrito.Correcto;
        }, cancellationToken);

    private Task<ResultadoCambioCarrito> GuardarCantidadAsync(
        int usuarioId, int productoId, int cantidad, bool sumar, CancellationToken cancellationToken) =>
        carritos.GuardarCambioAsync(usuarioId, ResultadoCambioCarrito.UsuarioInactivo, async () =>
        {
            var carrito = await carritos.CargarParaCambioAsync(usuarioId, productoId, cancellationToken);
            var detalle = carrito?.Detalles.SingleOrDefault();
            if (!sumar && detalle is null)
                return ResultadoCambioCarrito.ProductoFueraDelCarrito;

            var producto = await carritos.BuscarProductoAsync(productoId, cancellationToken);
            if (producto is null)
                return ResultadoCambioCarrito.ProductoNoEncontrado;
            if (!producto.Disponible)
                return ResultadoCambioCarrito.ProductoNoDisponible;

            var cantidadNueva = (long)cantidad + (sumar ? detalle?.Cantidad ?? 0 : 0);
            if (cantidadNueva > producto.Stock)
                return ResultadoCambioCarrito.StockInsuficiente;

            if (detalle is not null)
            {
                detalle.Cantidad = (int)cantidadNueva;
                return ResultadoCambioCarrito.Correcto;
            }

            detalle = new DetalleCarrito
            {
                ProductoId = productoId,
                Cantidad = cantidad,
                UsuarioId = usuarioId
            };

            if (carrito is null)
            {
                carrito = new Carrito { UsuarioId = usuarioId };
                carrito.Detalles.Add(detalle);
                carritos.Agregar(carrito);
            }
            else
            {
                carrito.Detalles.Add(detalle);
            }

            return ResultadoCambioCarrito.Correcto;
        }, cancellationToken);
}
