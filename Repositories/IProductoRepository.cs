using online_store_backend.Models;

namespace online_store_backend.Repositories;

public interface IProductoRepository
{
    Task<List<Producto>> ProductosAsync(
        bool todos, int? categoriaId, string? buscar, CancellationToken ct);
    Task<Producto?> ProductoAsync(int id, bool todos, CancellationToken ct);
    void Agregar(Producto producto);
    Task GuardarAsync(CancellationToken ct);
}
