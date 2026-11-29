using Microsoft.EntityFrameworkCore;
using online_store_backend.Data;
using online_store_backend.DTOs;
using online_store_backend.Models;

namespace online_store_backend.Repositories;

public class CarritoPostgreSqlRepository(PostgreSqlDbContext db) : ICarritoRepository
{
    public Task<CarritoDto?> ConsultarAsync(int usuarioId, CancellationToken cancellationToken) =>
        db.Usuarios.AsNoTracking()
            .Where(usuario => usuario.Id == usuarioId && usuario.Activo)
            .Select(usuario => db.Carritos.Where(carrito => carrito.UsuarioId == usuario.Id)
                .Select(carrito => new CarritoDto(carrito.Id,
                    carrito.Detalles.OrderBy(detalle => detalle.Id)
                        .Select(detalle => new DetalleCarritoDto(
                            detalle.ProductoId,
                            detalle.Producto.Nombre,
                            detalle.Producto.ImagenUrl,
                            detalle.Producto.Precio,
                            detalle.Cantidad,
                            detalle.Producto.Disponible,
                            detalle.Producto.Stock))
                        .ToList()))
                .FirstOrDefault())
            .SingleOrDefaultAsync(cancellationToken);

    public Task<bool> ExisteUsuarioActivoAsync(int usuarioId, CancellationToken cancellationToken) =>
        db.Usuarios.AnyAsync(usuario => usuario.Id == usuarioId && usuario.Activo, cancellationToken);

    public Task<Carrito?> CargarParaCambioAsync(int usuarioId, int productoId, CancellationToken cancellationToken) =>
        db.Carritos.Include(carrito => carrito.Detalles.Where(detalle => detalle.ProductoId == productoId))
            .SingleOrDefaultAsync(carrito => carrito.UsuarioId == usuarioId, cancellationToken);

    public Task<Producto?> BuscarProductoAsync(int productoId, CancellationToken cancellationToken) =>
        db.Productos.AsNoTracking().SingleOrDefaultAsync(producto => producto.Id == productoId, cancellationToken);

    public void Agregar(Carrito carrito) => db.Carritos.Add(carrito);

    public void Quitar(DetalleCarrito detalle) => db.DetallesCarrito.Remove(detalle);

    public async Task<T> GuardarCambioAsync<T>(
        int usuarioId, T sinUsuario, Func<Task<T>> cambio, CancellationToken cancellationToken)
    {
        await using var transaccion = await db.Database.BeginTransactionAsync(cancellationToken);
        // Serializa los cambios del mismo cliente, incluso al crear su primer carrito.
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
}
