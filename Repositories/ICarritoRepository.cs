using online_store_backend.Models;

namespace online_store_backend.Repositories
{
    public interface ICarritoRepository
    {
        Carrito? ObtenerCarrito(int usuarioId);
        Carrito CrearCarrito(int usuarioId);
        List<DetalleCarrito> ObtenerItems(int usuarioId);
        DetalleCarrito? ObtenerItem(int usuarioId, int productoId);
        DetalleCarrito AgregarItem(DetalleCarrito detalle);
        bool ActualizarCantidad(int usuarioId, int productoId, int cantidad);
        bool EliminarItem(int usuarioId, int productoId);
        void VaciarItems(int usuarioId);
    }
}