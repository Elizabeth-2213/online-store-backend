using Microsoft.EntityFrameworkCore;
using Npgsql;
using online_store_backend.Data;
using online_store_backend.Models;

namespace online_store_backend.Repositories;

public class UsuarioAuthPostgreSqlRepository(PostgreSqlDbContext db) : IUsuarioAuthRepository
{
    public Task<Usuario?> BuscarActivoAsync(int id, CancellationToken ct) =>
        db.Usuarios.SingleOrDefaultAsync(usuario => usuario.Id == id && usuario.Activo, ct);

    public async Task<bool> GuardarPerfilAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Usuarios_Correo" })
        {
            return false;
        }
    }

    public Task<Usuario?> BuscarParaLoginAsync(string correo, CancellationToken cancellationToken) =>
        db.Usuarios.AsNoTracking()
            .SingleOrDefaultAsync(usuario => usuario.Correo == correo && usuario.Activo, cancellationToken);

    public async Task<bool> RegistrarAsync(Usuario usuario, CancellationToken cancellationToken)
    {
        db.Usuarios.Add(usuario);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "IX_Usuarios_Correo" })
        {
            return false;
        }
    }
}
