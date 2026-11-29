using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Services;

namespace online_store_backend.Controllers;

[ApiController]
[Route("api/direcciones")]
[Authorize(Policy = "UsuarioIdentificado", Roles = "Cliente")]
public class DireccionesController(IDireccionService service) : ControllerBase
{
    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);

    [HttpGet]
    public Task<List<Direccion>> Listar(CancellationToken cancellationToken) =>
        service.ListarAsync(UsuarioId, cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Direccion>> Obtener(int id, CancellationToken cancellationToken)
    {
        var direccion = await service.ObtenerAsync(UsuarioId, id, cancellationToken);
        return direccion is null ? NotFound() : Ok(direccion);
    }

    [HttpPost]
    public async Task<ActionResult<Direccion>> Crear(
        DireccionSolicitud solicitud, CancellationToken cancellationToken)
    {
        var direccion = await service.CrearAsync(UsuarioId, solicitud, cancellationToken);
        if (direccion is null)
            return Forbid();

        return CreatedAtAction(nameof(Obtener), new { id = direccion.Id }, direccion);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id, DireccionSolicitud solicitud, CancellationToken cancellationToken) =>
        await service.ActualizarAsync(UsuarioId, id, solicitud, cancellationToken) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id, CancellationToken cancellationToken) =>
        await service.EliminarAsync(UsuarioId, id, cancellationToken) ? NoContent() : NotFound();
}
