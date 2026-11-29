using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services
{
    public class ProductoService : IProductoService
    {
        private readonly IProductoRepository _repository;

        public ProductoService(IProductoRepository repository)
        {
            _repository = repository;
        }

        public List<Producto> ObtenerTodos(string? categoria, string? busqueda)
        {
            return _repository.ObtenerTodos(categoria, busqueda);
        }

        public Producto? ObtenerPorId(int id)
        {
            return _repository.ObtenerPorId(id);
        }

        public Producto Crear(Producto producto)
        {
            ValidarProducto(producto);

            producto.Id = 0;

            return _repository.Crear(producto);
        }

        public bool Actualizar(int id, Producto producto)
        {
            ValidarProducto(producto);

            if (_repository.ObtenerPorId(id) == null)
            {
                return false;
            }

            // El ID de la ruta es el que se conserva.
            producto.Id = id;

            return _repository.Actualizar(producto);
        }

        public bool Eliminar(int id)
        {
            var producto = _repository.ObtenerPorId(id);

            if (producto == null)
            {
                return false;
            }

            return _repository.Eliminar(id);
        }

        private void ValidarProducto(Producto producto)
        {
            if (producto == null)
            {
                throw new ArgumentNullException(nameof(producto), "El producto no puede ser nulo.");
            }

            if (string.IsNullOrWhiteSpace(producto.Nombre))
            {
                throw new ArgumentException("El nombre del producto es obligatorio.");
            }

            if (producto.Precio <= 0)
            {
                throw new ArgumentException("El precio debe ser mayor a 0.");
            }

            if (producto.Stock < 0)
            {
                throw new ArgumentException("El stock no puede ser negativo.");
            }
        }
    }
}
