using online_store_backend.Data;
using online_store_backend.Models;

namespace online_store_backend.Repositories
{
    public class CarritoPostgreSqlRepository : ICarritoRepository
    {
        private readonly PostgreSqlDbContext _context;

        public CarritoPostgreSqlRepository(PostgreSqlDbContext context)
        {
            _context = context;
        }

        public Carrito? ObtenerCarrito(int usuarioId)
        {
            return _context.Carritos
                .FirstOrDefault(carrito => carrito.UsuarioId == usuarioId);
        }

        public Carrito CrearCarrito(int usuarioId)
        {
            var carrito = new Carrito
            {
                UsuarioId = usuarioId
            };

            _context.Carritos.Add(carrito);
            _context.SaveChanges();

            return carrito;
        }

        public List<DetalleCarrito> ObtenerItems(int usuarioId)
        {
            return _context.DetallesCarrito
                .Where(detalle => _context.Carritos.Any(carrito =>
                    carrito.Id == detalle.CarritoId &&
                    carrito.UsuarioId == usuarioId))
                .ToList();
        }

        public DetalleCarrito? ObtenerItem(int usuarioId, int productoId)
        {
            return _context.DetallesCarrito
                .FirstOrDefault(detalle =>
                    detalle.ProductoId == productoId &&
                    _context.Carritos.Any(carrito =>
                        carrito.Id == detalle.CarritoId &&
                        carrito.UsuarioId == usuarioId));
        }

        public DetalleCarrito AgregarItem(DetalleCarrito detalle)
        {
            _context.DetallesCarrito.Add(detalle);
            _context.SaveChanges();

            return detalle;
        }

        public bool ActualizarCantidad(int usuarioId, int productoId, int cantidad)
        {
            var detalle = ObtenerItem(usuarioId, productoId);

            if (detalle == null)
                return false;

            detalle.Cantidad = cantidad;
            _context.SaveChanges();

            return true;
        }

        public bool EliminarItem(int usuarioId, int productoId)
        {
            var detalle = ObtenerItem(usuarioId, productoId);

            if (detalle == null)
                return false;

            _context.DetallesCarrito.Remove(detalle);
            _context.SaveChanges();

            return true;
        }

        public void VaciarItems(int usuarioId)
        {
            var items = ObtenerItems(usuarioId);

            _context.DetallesCarrito.RemoveRange(items);
            _context.SaveChanges();
        }
    }
}