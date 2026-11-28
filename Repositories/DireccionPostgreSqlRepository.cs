using Microsoft.EntityFrameworkCore;
using online_store_backend.Data;
using online_store_backend.Models;

namespace online_store_backend.Repositories;

public class DireccionPostgreSqlRepository(PostgreSqlDbContext db) : IDireccionRepository
{
    public Task<List<Direccion>> ListarAsync(int usuarioId, CancellationToken cancellationToken) =>
        DireccionesDe(usuarioId).AsNoTracking()
            .OrderByDescending(direccion => direccion.Predeterminada)
            .ThenBy(direccion => direccion.Id)
            .ToListAsync(cancellationToken);

    public Task<Direccion?> ObtenerAsync(int usuarioId, int id, CancellationToken cancellationToken) =>
        DireccionesDe(usuarioId)
            .SingleOrDefaultAsync(direccion => direccion.Id == id, cancellationToken);

    public Task<Direccion?> ObtenerPrimeraAsync(int usuarioId, CancellationToken cancellationToken) =>
        DireccionesDe(usuarioId).OrderBy(direccion => direccion.Id)
            .FirstOrDefaultAsync(cancellationToken);

    public Task DesmarcarPredeterminadaAsync(int usuarioId, CancellationToken cancellationToken) =>
        DireccionesDe(usuarioId).Where(direccion => direccion.Predeterminada)
            .ExecuteUpdateAsync(cambio => cambio.SetProperty(direccion => direccion.Predeterminada, false),
                cancellationToken);

    public void Agregar(Direccion direccion) => db.Direcciones.Add(direccion);

    public async Task EliminarAsync(Direccion direccion, CancellationToken cancellationToken)
    {
        db.Direcciones.Remove(direccion);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<T> GuardarCambioAsync<T>(
        int usuarioId, T sinUsuario, Func<Task<T>> cambio, CancellationToken cancellationToken)
    {
        await using var transaccion = await db.Database.BeginTransactionAsync(cancellationToken);
        // El bloqueo por usuario también cubre el caso en que todavía no hay direcciones.
        var usuario = await db.Database.SqlQuery<int>(
            $"""SELECT "Id" AS "Value" FROM "Usuarios" WHERE "Id" = {usuarioId} AND "Activo" FOR UPDATE""")
            .ToListAsync(cancellationToken);
        if (usuario.Count == 0)
            return sinUsuario;

        var resultado = await cambio();
        await db.SaveChangesAsync(cancellationToken);
        await transaccion.CommitAsync(cancellationToken);
        return resultado;
    }

    private IQueryable<Direccion> DireccionesDe(int usuarioId) =>
        db.Direcciones.Where(direccion => direccion.UsuarioId == usuarioId &&
            db.Usuarios.Any(usuario => usuario.Id == usuarioId && usuario.Activo));
}
