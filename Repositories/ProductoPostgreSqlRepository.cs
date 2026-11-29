using Microsoft.EntityFrameworkCore;
using online_store_backend.Data;
using online_store_backend.Models;

namespace online_store_backend.Repositories;

public class ProductoPostgreSqlRepository(PostgreSqlDbContext db) : IProductoRepository
{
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

    public Task<Producto?> ProductoAsync(int id, bool todos, CancellationToken ct) =>
        Productos(todos).SingleOrDefaultAsync(p => p.Id == id, ct);

    private IQueryable<Producto> Productos(bool todos) =>
        db.Productos.Where(p => todos || (p.Disponible &&
            p.CategoriaRelacion != null && p.CategoriaRelacion.Activo));

    public void Agregar(Producto producto) => db.Productos.Add(producto);

    public Task GuardarAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
