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

        modelBuilder.Entity<Categoria>()
            .HasIndex(categoria => categoria.Nombre)
            .IsUnique();

        modelBuilder.Entity<Producto>()
            .Property(producto => producto.Precio)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Producto>()
            .HasOne(producto => producto.CategoriaRelacion)
            .WithMany()
            .HasForeignKey(producto => producto.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Carrito>()
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(carrito => carrito.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Carrito>()
            .HasIndex(carrito => carrito.UsuarioId)
            .IsUnique();

        modelBuilder.Entity<Carrito>().HasMany(carrito => carrito.Detalles)
            .WithOne()
            .HasForeignKey(detalle => detalle.CarritoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DetalleCarrito>()
            .HasOne(detalle => detalle.Producto)
            .WithMany()
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DetalleCarrito>()
            .HasIndex(detalle => new { detalle.CarritoId, detalle.ProductoId })
            .IsUnique();

        modelBuilder.Entity<DetalleCarrito>()
            .ToTable(tabla => tabla.HasCheckConstraint(
                "CK_DetallesCarrito_Cantidad_Positive", "\"Cantidad\" > 0"));
        
        modelBuilder.HasSequence<int>("FolioPedidos");
        
        var pedidos = modelBuilder.Entity<Pedido>();
        
        pedidos.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(pedido => pedido.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
        
        pedidos.HasMany(pedido => pedido.Detalles)
            .WithOne()
            .HasForeignKey(detalle => detalle.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);
        
        pedidos.Property(pedido => pedido.Folio)
            .HasDefaultValueSql("nextval('\"FolioPedidos\"')::integer");
        
        pedidos.HasIndex(pedido => pedido.Folio).IsUnique();
        
        pedidos.Property(pedido => pedido.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(EstadoPedido.Pendiente);
        
        pedidos.Property(pedido => pedido.Subtotal).HasPrecision(28, 2);
        pedidos.Property(pedido => pedido.CostoEnvio).HasPrecision(28, 2);
        pedidos.Property(pedido => pedido.Total).HasPrecision(28, 2);
        
        var detallesPedido = modelBuilder.Entity<DetallePedido>();
        
        detallesPedido.HasOne<Producto>()
            .WithMany()
            .HasForeignKey(detalle => detalle.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
        
        detallesPedido.HasIndex(detalle => new { detalle.PedidoId, detalle.ProductoId });
        
        detallesPedido.Property(detalle => detalle.PrecioUnitario).HasPrecision(10, 2);
        
        detallesPedido.ToTable(tabla => tabla.HasCheckConstraint(
            "CK_DetallesPedido_Cantidad_Positive", "\"Cantidad\" > 0"));
        /*modelBuilder.Entity<Pedido>()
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

        modelBuilder.Entity<DetallePedido>()
            .HasIndex(detalle => new { detalle.PedidoId, detalle.ProductoId });

        modelBuilder.Entity<DetallePedido>()
            .ToTable(tabla => tabla.HasCheckConstraint(
                "CK_DetallesPedido_Cantidad_Positive", "\"Cantidad\" > 0"));*/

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
