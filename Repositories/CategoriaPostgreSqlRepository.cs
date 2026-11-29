using Microsoft.EntityFrameworkCore;
using Npgsql;
using online_store_backend.Data;
using online_store_backend.Models;

namespace online_store_backend.Repositories;

public class CategoriaPostgreSqlRepository(PostgreSqlDbContext db) : ICategoriaRepository
{
    public Task<List<Categoria>> CategoriasAsync(bool todas, CancellationToken ct) =>
        db.Categorias.AsNoTracking().Where(c => todas || c.Activo)
            .OrderBy(c => c.Nombre).ToListAsync(ct);

    public Task<Categoria?> CategoriaAsync(int id, CancellationToken ct) =>
        db.Categorias.SingleOrDefaultAsync(c => c.Id == id, ct);

    public void Agregar(Categoria categoria) => db.Categorias.Add(categoria);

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
