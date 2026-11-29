using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services
{
    public class CarritoService : ICarritoService
    {
        private const decimal CostoEnvio = 99m;
        private const decimal MinimoEnvioGratis = 999m;

        private readonly ICarritoRepository _carritoRepository;
        private readonly IProductoRepository _productoRepository;

        public CarritoService(
            ICarritoRepository carritoRepository,
            IProductoRepository productoRepository)
        {
            _carritoRepository = carritoRepository;
            _productoRepository = productoRepository;
        }

        public CarritoRespuestaDto ObtenerCarrito(int usuarioId)
        {
            return CrearRespuesta(usuarioId);
        }

        public CarritoRespuestaDto AgregarItem(
            int usuarioId, CarritoItemSolicitud solicitud)
        {
            if (solicitud == null)
                throw new ArgumentNullException(nameof(solicitud));

            ValidarCantidad(solicitud.Cantidad);

            var producto = _productoRepository.ObtenerPorId(solicitud.ProductoId);

            if (producto == null)
                throw new InvalidOperationException("El producto no está disponible.");

            var carrito = _carritoRepository.ObtenerCarrito(usuarioId)
                ?? _carritoRepository.CrearCarrito(usuarioId);

            var existente = _carritoRepository.ObtenerItem(
                usuarioId, solicitud.ProductoId);

            long cantidadFinal = (existente?.Cantidad ?? 0) + (long)solicitud.Cantidad;

            if (cantidadFinal > producto.Stock)
                throw new InvalidOperationException("La cantidad supera el stock disponible.");

            if (existente == null)
            {
                _carritoRepository.AgregarItem(new DetalleCarrito
                {
                    CarritoId = carrito.Id,
                    ProductoId = producto.Id,
                    Cantidad = solicitud.Cantidad,
                    UsuarioId = usuarioId
                });
            }
            else
            {
                _carritoRepository.ActualizarCantidad(
                    usuarioId, producto.Id, (int)cantidadFinal);
            }

            return CrearRespuesta(usuarioId);
        }

        public CarritoRespuestaDto? ActualizarCantidad(
            int usuarioId, int productoId, int cantidad)
        {
            ValidarCantidad(cantidad);

            var detalle = _carritoRepository.ObtenerItem(usuarioId, productoId);

            if (detalle == null)
                return null;

            var producto = _productoRepository.ObtenerPorId(productoId);

            if (producto == null)
                throw new InvalidOperationException("El producto no está disponible.");

            if (cantidad > producto.Stock)
                throw new InvalidOperationException("La cantidad supera el stock disponible.");

            _carritoRepository.ActualizarCantidad(usuarioId, productoId, cantidad);

            return CrearRespuesta(usuarioId);
        }

        public bool EliminarItem(int usuarioId, int productoId)
        {
            return _carritoRepository.EliminarItem(usuarioId, productoId);
        }

        public CarritoRespuestaDto VaciarItems(int usuarioId)
        {
            _carritoRepository.VaciarItems(usuarioId);
            return CrearRespuesta(usuarioId);
        }

        private CarritoRespuestaDto CrearRespuesta(int usuarioId)
        {
            var respuesta = new CarritoRespuestaDto();

            foreach (var detalle in _carritoRepository.ObtenerItems(usuarioId))
            {
                var producto = _productoRepository.ObtenerPorId(detalle.ProductoId);

                if (producto == null)
                    continue;

                var importe = producto.Precio * detalle.Cantidad;

                respuesta.Items.Add(new CarritoItemRespuestaDto
                {
                    ProductoId = producto.Id,
                    Nombre = producto.Nombre,
                    PrecioUnitario = producto.Precio,
                    Cantidad = detalle.Cantidad,
                    Importe = importe
                });

                respuesta.Subtotal += importe;
            }

            respuesta.Envio = respuesta.Subtotal == 0
                ? 0
                : respuesta.Subtotal < MinimoEnvioGratis ? CostoEnvio : 0;

            respuesta.Total = respuesta.Subtotal + respuesta.Envio;

            return respuesta;
        }

        private static void ValidarCantidad(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentException("La cantidad debe ser mayor que cero.");
        }
    }
}