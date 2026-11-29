using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.DTOs;
using online_store_backend.Services;

namespace online_store_backend.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize(Policy = "UsuarioIdentificado", Roles = "Cliente")]
public class PedidosController(PedidoService pedidos) : ControllerBase
{
    private int UsuarioId => int.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier)!,
        CultureInfo.InvariantCulture);

    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var lista = await pedidos.ListarPropiosAsync(UsuarioId, cancellationToken);
        return Ok(lista);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(
        int id, CancellationToken cancellationToken)
    {
        var pedido = await pedidos.ObtenerPropioAsync(
            UsuarioId, id, cancellationToken);

        return pedido is null ? NotFound() : Ok(pedido);
    }

    [HttpPost]
    public async Task<IActionResult> Crear(
        CrearPedidoDto solicitud, CancellationToken cancellationToken)
    {
        var resultado = await pedidos.CrearAsync(
            UsuarioId, solicitud, cancellationToken);

        if (resultado.Pedido is not { } pedido)
            return Conflict(new { mensaje = resultado.Error });

        return CreatedAtAction(nameof(Obtener), new { id = pedido.Id }, pedido);
    }
    [HttpPut("{id:int}/cancelar")]
    [HttpPost("{id:int}/cancelar")]
    public async Task<IActionResult> Cancelar(
        int id, CancellationToken cancellationToken)
    {
        var resultado = await pedidos.CancelarPropioAsync(
            UsuarioId, id, cancellationToken);

        return resultado switch
        {
            ResultadoCancelacionPedido.Cancelado => NoContent(),
            ResultadoCancelacionPedido.NoEncontrado => NotFound(),
            _ => Conflict(new { mensaje = "Solo se pueden cancelar pedidos pendientes." })
        };
    }
}
