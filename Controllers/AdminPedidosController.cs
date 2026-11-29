using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Services;

namespace online_store_backend.Controllers;

[ApiController]
[Route("api/admin/pedidos")]
[Authorize(Policy = "UsuarioIdentificado", Roles = "Administrador")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AdminPedidosController(PedidoService pedidos) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(
        [FromQuery] string? estado, CancellationToken cancellationToken)
    {
        EstadoPedido? filtro = null;

        if (!string.IsNullOrWhiteSpace(estado))
        {
            if (!LeerEstado(estado, out var estadoValido))
                return BadRequest(new { mensaje = "El estado no es válido." });

            filtro = estadoValido;
        }

        return Ok(await pedidos.ListarAdminAsync(filtro, cancellationToken));
    }
     [HttpGet("/api/admin/resumen")]
    [HttpGet("resumen")]
    public async Task<IActionResult> Resumen(CancellationToken cancellationToken)
    {
        return Ok(await pedidos.ResumenAsync(cancellationToken));
    }
    [HttpGet("/api/admin/resumen")]
    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(
        int id, CambiarEstadoPedidoDto solicitud, CancellationToken cancellationToken)
    {
        if (!LeerEstado(solicitud.Estado, out var estado))
            return BadRequest(new { mensaje = "El estado no es válido." });

        var resultado = await pedidos.CambiarEstadoAsync(id, estado, cancellationToken);

        return resultado switch
        {
            ResultadoCambioEstadoPedido.Actualizado => NoContent(),
            ResultadoCambioEstadoPedido.NoEncontrado => NotFound(),
            _ => Conflict(new { mensaje = "Ese cambio de estado no está permitido." })
        };
    }

    private static bool LeerEstado(string texto, out EstadoPedido estado) =>
        Enum.TryParse(texto.Trim(), ignoreCase: true, out estado) &&
        string.Equals(estado.ToString(), texto.Trim(), StringComparison.OrdinalIgnoreCase);
}
