using online_store_backend.DTOs;

namespace online_store_backend.Services;

public interface ICategoriaService
{
    Task<CategoriaDto[]> CategoriasAsync(bool todas, CancellationToken ct);
    Task<CategoriaDto?> ObtenerActivaAsync(int id, CancellationToken ct);
    Task<(ResultadoCatalogo Resultado, CategoriaDto? Item)> GuardarCategoriaAsync(
        int? id, CategoriaSolicitud solicitud, CancellationToken ct);
    Task<bool> DesactivarCategoriaAsync(int id, CancellationToken ct);
}
