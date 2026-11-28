using Microsoft.EntityFrameworkCore;
using online_store_backend.Models;

namespace online_store_backend.Data;

public class PostgreSqlDbContext(DbContextOptions<PostgreSqlDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().HasIndex(usuario => usuario.Correo).IsUnique();
        modelBuilder.Entity<Usuario>().Ignore(usuario => usuario.Contrasena);

        var direcciones = modelBuilder.Entity<Direccion>();
        direcciones.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(direccion => direccion.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        direcciones.HasIndex(direccion => new { direccion.UsuarioId, direccion.Id });
        direcciones.HasIndex(direccion => direccion.UsuarioId, "IX_Direcciones_Predeterminada")
            .IsUnique()
            .HasFilter("\"Predeterminada\"");
    }
}
