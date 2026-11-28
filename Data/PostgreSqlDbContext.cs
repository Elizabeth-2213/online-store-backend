using Microsoft.EntityFrameworkCore;
using online_store_backend.Models;

namespace online_store_backend.Data;

public class PostgreSqlDbContext(DbContextOptions<PostgreSqlDbContext> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Direccion> Direcciones => Set<Direccion>();
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<Carrito> Carritos => Set<Carrito>();
    public DbSet<DetalleCarrito> DetallesCarrito => Set<DetalleCarrito>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<DetallePedido> DetallesPedido => Set<DetallePedido>();


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().HasIndex(usuario => usuario.Correo).IsUnique();
        modelBuilder.Entity<Usuario>().Ignore(usuario => usuario.Contrasena);
        modelBuilder.Entity<Carrito>().HasOne<Usuario>().WithMany().HasForeignKey(carrito => carrito.UsuarioId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Carrito>().HasIndex(carrito => carrito.UsuarioId).IsUnique();

        modelBuilder.Entity<DetalleCarrito>().HasOne<Carrito>()
            .WithMany()
            .HasForeignKey(detalle => detalle.CarritoId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<DetalleCarrito>()
            .HasOne<Producto>()
            .WithMany()
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pedido>()
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(pedido => pedido.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        
        modelBuilder.Entity<DetallePedido>()
            .HasOne<Pedido>()
            .WithMany()
            .HasForeignKey(detalle => detalle.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DetallePedido>()
            .HasOne<Producto>()
            .WithMany()
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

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
