using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.DTOs;
using online_store_backend.Services;

namespace online_store_backend.Controllers;

[ApiController]
[Route("api/carrito")]
[Authorize(Policy = "UsuarioIdentificado", Roles = "Cliente")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class CarritoController(ICarritoService carritos) : ControllerBase
{
    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);

    [HttpGet]
    public async Task<ActionResult<CarritoDto>> Consultar(CancellationToken cancellationToken)
    {
        var carrito = await carritos.ConsultarAsync(UsuarioId, cancellationToken);
        return carrito is null ? Forbid() : Ok(carrito);
    }

    [HttpPost("items")]
    public async Task<IActionResult> Agregar(AgregarCarritoDto solicitud, CancellationToken cancellationToken) =>
        Responder(await carritos.AgregarAsync(UsuarioId, solicitud, cancellationToken));

    [HttpPut("items/{productoId:int:min(1)}")]
    public async Task<IActionResult> Actualizar(
        int productoId, CantidadCarritoDto solicitud, CancellationToken cancellationToken) =>
        Responder(await carritos.ActualizarAsync(UsuarioId, productoId, solicitud, cancellationToken));

    [HttpDelete("items/{productoId:int:min(1)}")]
    public async Task<IActionResult> Eliminar(int productoId, CancellationToken cancellationToken) =>
        Responder(await carritos.EliminarAsync(UsuarioId, productoId, cancellationToken));

    private IActionResult Responder(ResultadoCambioCarrito resultado) => resultado switch
    {
        ResultadoCambioCarrito.Correcto => NoContent(),
        ResultadoCambioCarrito.UsuarioInactivo => Forbid(),
        ResultadoCambioCarrito.ProductoNoEncontrado => NotFound(new { mensaje = "El producto no existe." }),
        ResultadoCambioCarrito.ProductoNoDisponible => Conflict(new { mensaje = "El producto no está disponible." }),
        ResultadoCambioCarrito.ProductoFueraDelCarrito => NotFound(new { mensaje = "El producto no está en tu carrito." }),
        ResultadoCambioCarrito.StockInsuficiente => Conflict(new { mensaje = "No hay suficiente stock para esa cantidad." }),
        _ => throw new ArgumentOutOfRangeException(nameof(resultado))
    };
}
