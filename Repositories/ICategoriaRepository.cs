using online_store_backend.Models;

namespace online_store_backend.Repositories;

public interface ICategoriaRepository
{
    Task<List<Categoria>> CategoriasAsync(bool todas, CancellationToken ct);
    Task<Categoria?> CategoriaAsync(int id, CancellationToken ct);
    void Agregar(Categoria categoria);
    Task<bool> GuardarAsync(CancellationToken ct);
}
