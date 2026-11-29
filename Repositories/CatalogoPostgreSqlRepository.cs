using Microsoft.EntityFrameworkCore;
using Npgsql;
using online_store_backend.Data;
using online_store_backend.Models;

namespace online_store_backend.Repositories;

public interface ICatalogoRepository
{
    Task<List<Categoria>> CategoriasAsync(bool todas, CancellationToken ct);
    Task<List<Producto>> ProductosAsync(
        bool todos, int? categoriaId, string? buscar, CancellationToken ct);
    Task<Categoria?> CategoriaAsync(int id, CancellationToken ct);
    Task<Producto?> ProductoAsync(int id, bool todos, CancellationToken ct);
    void Agregar(Categoria categoria);
    void Agregar(Producto producto);
    Task<bool> GuardarAsync(CancellationToken ct);
}

public class CatalogoPostgreSqlRepository(PostgreSqlDbContext db) : ICatalogoRepository
{
    public Task<List<Categoria>> CategoriasAsync(bool todas, CancellationToken ct) =>
        db.Categorias.AsNoTracking().Where(c => todas || c.Activo)
            .OrderBy(c => c.Nombre).ToListAsync(ct);

    public Task<List<Producto>> ProductosAsync(
        bool todos, int? categoriaId, string? buscar, CancellationToken ct)
    {
        var consulta = Productos(todos).AsNoTracking();
        if (categoriaId.HasValue) consulta = consulta.Where(p => p.CategoriaId == categoriaId);
        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var termino = buscar.Trim().ToLowerInvariant();
            consulta = consulta.Where(p => p.Nombre.ToLower().Contains(termino));
        }
        return consulta.OrderBy(p => p.Id).ToListAsync(ct);
    }

    public Task<Categoria?> CategoriaAsync(int id, CancellationToken ct) =>
        db.Categorias.SingleOrDefaultAsync(c => c.Id == id, ct);

    public Task<Producto?> ProductoAsync(int id, bool todos, CancellationToken ct) =>
        Productos(todos).SingleOrDefaultAsync(p => p.Id == id, ct);

    private IQueryable<Producto> Productos(bool todos) =>
        db.Productos.Where(p => todos || (p.Disponible &&
            p.CategoriaRelacion != null && p.CategoriaRelacion.Activo));

    public void Agregar(Categoria categoria) => db.Categorias.Add(categoria);
    public void Agregar(Producto producto) => db.Productos.Add(producto);

    public async Task<bool> GuardarAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Categorias_Nombre" })
        {
            return false;
        }
    }
}
