using online_store_backend.Models;

namespace online_store_backend.Repositories;

public interface IProductoRepository
    {
        List<Producto> ObtenerTodos(string? categoria, string? busqueda);
        Producto? ObtenerPorId(int id);
        Producto Crear(Producto producto);
        bool Actualizar(Producto producto);
        bool Eliminar(int id);
    }
