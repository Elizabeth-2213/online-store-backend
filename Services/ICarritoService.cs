using online_store_backend.DTOs;

namespace online_store_backend.Services
{
    public interface ICarritoService
    {
        CarritoRespuestaDto ObtenerCarrito(int usuarioId);
        CarritoRespuestaDto AgregarItem(int usuarioId, CarritoItemSolicitud solicitud);
        CarritoRespuestaDto? ActualizarCantidad(int usuarioId, int productoId, int cantidad);
        bool EliminarItem(int usuarioId, int productoId);
        CarritoRespuestaDto VaciarItems(int usuarioId);
    }
}