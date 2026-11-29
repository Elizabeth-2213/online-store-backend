using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services;

public enum ResultadoCancelacionPedido
{
    Cancelado,
    NoEncontrado,
    NoPermitido
}

public enum ResultadoCambioEstadoPedido
{
    Actualizado,
    NoEncontrado,
    NoPermitido
}

public class PedidoService(PedidoPostgreSqlRepository repositorio)
{
    public async Task<IReadOnlyList<PedidoDto>> ListarPropiosAsync(
        int usuarioId, CancellationToken cancellationToken)
    {
        var pedidos = await repositorio.ListarPropiosAsync(
            usuarioId, cancellationToken);

        return pedidos.Select(Convertir).ToArray();
    }

    public async Task<PedidoDto?> ObtenerPropioAsync(
        int usuarioId, int id, CancellationToken cancellationToken)
    {
        var pedido = await repositorio.ObtenerPropioAsync(
            usuarioId, id, cancellationToken);

        return pedido is null ? null : Convertir(pedido);
    }

    public async Task<(PedidoDto? Pedido, string? Error)> CrearAsync(
        int usuarioId, CrearPedidoDto solicitud, CancellationToken cancellationToken)
    {
        var metodo = solicitud.MetodoPago.Trim();

        if (metodo is not ("Tarjeta" or "Transferencia" or "Pago contra entrega"))
            return (null, "Selecciona un método de pago válido.");

        var resultado = await repositorio.CrearDesdeCarritoAsync(
            usuarioId, solicitud.DireccionId, metodo, ReglasEnvio.Calcular,
            cancellationToken);

        return resultado.Pedido is { } pedido
            ? (Convertir(pedido), null)
            : (null, resultado.Error);
    }

    public async Task<ResultadoCancelacionPedido> CancelarPropioAsync(
        int usuarioId, int id, CancellationToken cancellationToken)
    {
        var resultado = await repositorio.GuardarEstadoAsync(
            id, usuarioId, EstadoPedido.Cancelado,
            actual => actual == EstadoPedido.Pendiente, cancellationToken);

        return resultado switch
        {
            ResultadoCambioEstadoPedido.Actualizado =>
                ResultadoCancelacionPedido.Cancelado,
            ResultadoCambioEstadoPedido.NoEncontrado =>
                ResultadoCancelacionPedido.NoEncontrado,
            _ => ResultadoCancelacionPedido.NoPermitido
        };
    }

    public async Task<IReadOnlyList<PedidoDto>> ListarAdminAsync(
        EstadoPedido? estado, CancellationToken cancellationToken)
    {
        var pedidos = await repositorio.ListarAdminAsync(
            estado, cancellationToken);

        return pedidos.Select(Convertir).ToArray();
    }

    public Task<ResultadoCambioEstadoPedido> CambiarEstadoAsync(
        int id, EstadoPedido nuevo, CancellationToken cancellationToken)
    {
        return repositorio.GuardarEstadoAsync(
            id, null, nuevo,
            actual => CambioPermitido(actual, nuevo), cancellationToken);
    }

    public async Task<ResumenPedidosDto> ResumenAsync(
        CancellationToken cancellationToken)
    {
        var grupos = await repositorio.ObtenerResumenAsync(cancellationToken);
        var cantidades = grupos.ToDictionary(grupo => grupo.Estado, grupo => grupo.Cantidad);

        var pedidosPorEstado = Enum.GetValues<EstadoPedido>().ToDictionary(
            estado => estado.ToString(),
            estado => cantidades.GetValueOrDefault(estado));

        var totalVendido = grupos
            .Where(grupo => grupo.Estado is EstadoPedido.Pagado
                or EstadoPedido.Enviado or EstadoPedido.Entregado)
            .Sum(grupo => grupo.Importe);

     var stockBajo = await repositorio.ObtenerStockBajoAsync(cancellationToken);
        return new ResumenPedidosDto(
            grupos.Sum(grupo => grupo.Cantidad), totalVendido, pedidosPorEstado, stockBajo);

    }

    private static bool CambioPermitido(EstadoPedido actual, EstadoPedido nuevo) =>
        (actual, nuevo) switch
        {
            (EstadoPedido.Pendiente, EstadoPedido.Pagado or EstadoPedido.Cancelado) => true,
            (EstadoPedido.Pagado, EstadoPedido.Enviado or EstadoPedido.Cancelado) => true,
            (EstadoPedido.Enviado, EstadoPedido.Entregado) => true,
            _ => false
        };

    private static PedidoDto Convertir(Pedido pedido) =>
        new(
            pedido.Id,
            $"HIL-{pedido.Folio:D4}",
            pedido.FechaUtc,
            pedido.Direccion,
            pedido.MetodoPago,
            pedido.Estado.ToString(),
            pedido.Subtotal,
            pedido.CostoEnvio,
            pedido.Total,
            pedido.Detalles.Select(detalle => new DetallePedidoDto(
                detalle.ProductoId,
                detalle.NombreProducto,
                detalle.ImagenUrl,
                detalle.Cantidad,
                detalle.PrecioUnitario,
                detalle.Cantidad * detalle.PrecioUnitario)).ToArray());
}
