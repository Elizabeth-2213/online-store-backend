using online_store_backend.Data;
using online_store_backend.Models;

namespace online_store_backend.Repositories;

public class ProductoPostgreSqlRepository : IProductoRepository
{
    private readonly PostgreSqlDbContext _context;

    public ProductoPostgreSqlRepository(PostgreSqlDbContext context)
    {
        _context = context;
    }

    public List<Producto> ObtenerTodos(string? categoria, string? busqueda)
    {
        var consulta = _context.Productos
            .Where(producto => producto.Disponible);

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            var categoriaBuscada = categoria.Trim();
            consulta = consulta.Where(producto => _context.Categorias.Any(categoriaEntidad =>
                categoriaEntidad.Id == producto.CategoriaId &&
                categoriaEntidad.Nombre == categoriaBuscada &&
                categoriaEntidad.Activo));
        }

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            var textoBuscado = busqueda.Trim();
            consulta = consulta.Where(producto =>
                producto.Nombre.Contains(textoBuscado) ||
                producto.Descripcion.Contains(textoBuscado));
        }

        return consulta.ToList();
    }

    public Producto? ObtenerPorId(int id)
    {
        return _context.Productos
            .FirstOrDefault(producto => producto.Id == id && producto.Disponible);
    }

    public Producto Crear(Producto producto)
    {
        producto.Id = 0;
        producto.Disponible = true;

        _context.Productos.Add(producto);
        _context.SaveChanges();

        return producto;
    }

    public bool Actualizar(Producto producto)
    {
        var existente = _context.Productos.Find(producto.Id);

        if (existente == null)
            return false;

        existente.Nombre = producto.Nombre;
        existente.Descripcion = producto.Descripcion;
        existente.Precio = producto.Precio;
        existente.Stock = producto.Stock;
        existente.ImagenUrl = producto.ImagenUrl;
        existente.CategoriaId = producto.CategoriaId;
        existente.Disponible = producto.Disponible;

        _context.SaveChanges();
        return true;
    }

    public bool Eliminar(int id)
    {
        var producto = _context.Productos.Find(id);

        if (producto == null)
            return false;

        producto.Disponible = false;
        _context.SaveChanges();

        return true;
    }
}
