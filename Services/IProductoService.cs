using online_store_backend.DTOs;

namespace online_store_backend.Services;

public interface IProductoService
{
    Task<ProductoDto[]> ProductosAsync(bool todos, int? categoriaId, string? buscar, CancellationToken ct);
    Task<ProductoDto?> ProductoAsync(int id, bool todos, CancellationToken ct);
    Task<(ResultadoCatalogo Resultado, ProductoDto? Item)> GuardarProductoAsync(
        int? id, ProductoSolicitud solicitud, CancellationToken ct);
    Task<bool> DesactivarProductoAsync(int id, CancellationToken ct);
}
