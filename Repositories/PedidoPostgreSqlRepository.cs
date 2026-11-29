using Microsoft.EntityFrameworkCore;
using online_store_backend.DTOs;
using online_store_backend.Data;
using online_store_backend.Models;
using online_store_backend.Services;

namespace online_store_backend.Repositories;

public record ResumenEstadoPedido(
    EstadoPedido Estado, int Cantidad, decimal Importe);

public class PedidoPostgreSqlRepository(PostgreSqlDbContext db)
{
    public Task<List<Pedido>> ListarPropiosAsync(
        int usuarioId, CancellationToken cancellationToken) =>
        PedidosDelCliente(usuarioId)
            .OrderByDescending(pedido => pedido.FechaUtc)
            .ThenByDescending(pedido => pedido.Id)
            .ToListAsync(cancellationToken);

    public Task<Pedido?> ObtenerPropioAsync(
        int usuarioId, int id, CancellationToken cancellationToken) =>
        PedidosDelCliente(usuarioId)
            .SingleOrDefaultAsync(pedido => pedido.Id == id, cancellationToken);

    public Task<List<Pedido>> ListarAdminAsync(
        EstadoPedido? estado, CancellationToken cancellationToken) =>
        db.Pedidos.AsNoTracking()
            .Include(pedido => pedido.Detalles)
            .Where(pedido => estado == null || pedido.Estado == estado)
            .OrderByDescending(pedido => pedido.FechaUtc)
            .ThenByDescending(pedido => pedido.Id)
            .ToListAsync(cancellationToken);

    public Task<List<ResumenEstadoPedido>> ObtenerResumenAsync(
        CancellationToken cancellationToken) =>
        db.Pedidos.AsNoTracking()
            .GroupBy(pedido => pedido.Estado)
            .Select(grupo => new ResumenEstadoPedido(
                grupo.Key, grupo.Count(), grupo.Sum(pedido => pedido.Total)))
            .ToListAsync(cancellationToken);

    public Task<List<ProductoStockBajoDto>> ObtenerStockBajoAsync(
        CancellationToken ct) =>
        db.Productos.AsNoTracking()
            .Where(p => p.Disponible && p.Stock <= 5)
            .OrderBy(p => p.Stock).ThenBy(p => p.Nombre)
            .Select(p => new ProductoStockBajoDto(p.Id, p.Nombre, p.Stock))
            .ToListAsync(ct);


    public async Task<(Pedido? Pedido, string? Error)> CrearDesdeCarritoAsync(
        int usuarioId,
        int direccionId,
        string metodoPago,
        Func<decimal, decimal> calcularEnvio,
        CancellationToken cancellationToken)
    {
        await using var transaccion =
            await db.Database.BeginTransactionAsync(cancellationToken);

        if (!await BloquearClienteAsync(usuarioId, cancellationToken))
            return (null, "La cuenta del cliente no está activa.");

        var direccion = await db.Direcciones.AsNoTracking()
            .SingleOrDefaultAsync(
                d => d.Id == direccionId && d.UsuarioId == usuarioId,
                cancellationToken);

        if (direccion is null)
            return (null, "Selecciona una dirección de tu cuenta.");

        var carrito = await db.Carritos.Include(c => c.Detalles)
            .SingleOrDefaultAsync(c => c.UsuarioId == usuarioId, cancellationToken);

        if (carrito is null || carrito.Detalles.Count == 0)
            return (null, "Tu carrito está vacío.");

        var ids = carrito.Detalles.Select(detalle => detalle.ProductoId).ToArray();
        var productos = await BloquearProductosAsync(ids, cancellationToken);

        foreach (var detalle in carrito.Detalles)
        {
            if (!productos.TryGetValue(detalle.ProductoId, out var producto)
                || !producto.Disponible
                || producto.Stock < detalle.Cantidad)
            {
                return (null, "Revisa el carrito. Un producto ya no tiene stock suficiente.");
            }
        }

        var pedido = new Pedido
        {
            UsuarioId = usuarioId,
            FechaUtc = DateTimeOffset.UtcNow,
            Direccion = FormatearDireccion(direccion),
            MetodoPago = metodoPago,
            Estado = EstadoPedido.Pendiente
        };

        foreach (var detalle in carrito.Detalles)
        {
            var producto = productos[detalle.ProductoId];

            pedido.Detalles.Add(new DetallePedido
            {
                ProductoId = producto.Id,
                NombreProducto = producto.Nombre,
                ImagenUrl = producto.ImagenUrl,
                Cantidad = detalle.Cantidad,
                PrecioUnitario = producto.Precio
            });

            producto.Stock -= detalle.Cantidad;
        }

        pedido.Subtotal = pedido.Detalles.Sum(
            detalle => detalle.Cantidad * detalle.PrecioUnitario);
        pedido.CostoEnvio = calcularEnvio(pedido.Subtotal);
        pedido.Total = pedido.Subtotal + pedido.CostoEnvio;

        db.Pedidos.Add(pedido);
        db.DetallesCarrito.RemoveRange(carrito.Detalles);

        await db.SaveChangesAsync(cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return (pedido, null);
    }

    public async Task<ResultadoCambioEstadoPedido> GuardarEstadoAsync(
        int id,
        int? usuarioId,
        EstadoPedido nuevo,
        Func<EstadoPedido, bool> cambioPermitido,
        CancellationToken cancellationToken)
    {
        await using var transaccion =
            await db.Database.BeginTransactionAsync(cancellationToken);

        if (usuarioId is int clienteId
            && !await BloquearClienteAsync(clienteId, cancellationToken))
        {
            return ResultadoCambioEstadoPedido.NoEncontrado;
        }

        var filas = await db.Pedidos.FromSql($"""
            SELECT * FROM "Pedidos" WHERE "Id" = {id} FOR UPDATE
            """).ToListAsync(cancellationToken);

        var pedido = filas.SingleOrDefault();

        if (pedido is null || (usuarioId.HasValue && pedido.UsuarioId != usuarioId.Value))
            return ResultadoCambioEstadoPedido.NoEncontrado;

        if (pedido.Estado == nuevo)
            return ResultadoCambioEstadoPedido.Actualizado;

        if (!cambioPermitido(pedido.Estado))
            return ResultadoCambioEstadoPedido.NoPermitido;

        if (nuevo == EstadoPedido.Cancelado)
        {
            var detalles = await db.DetallesPedido.AsNoTracking()
                .Where(detalle => detalle.PedidoId == id)
                .ToListAsync(cancellationToken);

            if (detalles.Count > 0)
            {
                var ids = detalles.Select(detalle => detalle.ProductoId).ToArray();
                var productos = await BloquearProductosAsync(ids, cancellationToken);

                foreach (var detalle in detalles)
                {
                    var producto = productos[detalle.ProductoId];
                    producto.Stock = checked(producto.Stock + detalle.Cantidad);
                }
            }
        }

        pedido.Estado = nuevo;
        await db.SaveChangesAsync(cancellationToken);
        await transaccion.CommitAsync(cancellationToken);

        return ResultadoCambioEstadoPedido.Actualizado;
    }

    private IQueryable<Pedido> PedidosDelCliente(int usuarioId) =>
        db.Pedidos.AsNoTracking()
            .Include(pedido => pedido.Detalles)
            .Where(pedido => pedido.UsuarioId == usuarioId &&
                db.Usuarios.Any(usuario =>
                    usuario.Id == usuarioId && usuario.Activo && usuario.Rol == "Cliente"));

    private async Task<bool> BloquearClienteAsync(
        int usuarioId, CancellationToken cancellationToken)
    {
        var filas = await db.Database.SqlQuery<int>($"""
            SELECT "Id" AS "Value"
            FROM "Usuarios"
            WHERE "Id" = {usuarioId} AND "Activo" AND "Rol" = 'Cliente'
            FOR UPDATE
            """).ToListAsync(cancellationToken);

        return filas.Count == 1;
    }

    private Task<Dictionary<int, Producto>> BloquearProductosAsync(
        int[] ids, CancellationToken cancellationToken) =>
        db.Productos.FromSql($"""
            SELECT * FROM "Productos"
            WHERE "Id" = ANY ({ids})
            ORDER BY "Id"
            FOR UPDATE
            """).ToDictionaryAsync(producto => producto.Id, cancellationToken);

    private static string FormatearDireccion(Direccion direccion)
    {
        var partes = new[]
        {
            $"{direccion.Calle} {direccion.NumeroExterior}".Trim(),
            string.IsNullOrWhiteSpace(direccion.NumeroInterior)
                ? ""
                : $"Int. {direccion.NumeroInterior}",
            direccion.Colonia,
            direccion.Ciudad,
            direccion.Estado,
            $"C.P. {direccion.CodigoPostal}",
            direccion.Referencias
        };

        return string.Join(", ", partes.Where(parte => !string.IsNullOrWhiteSpace(parte)));
    }
}
