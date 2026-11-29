using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.DTOs;
using online_store_backend.Services;

namespace online_store_backend.Controllers;

[ApiController]
[Route("api/productos")]
public class ProductosController(IProductoService productos) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Listar(int? categoriaId, string? buscar, CancellationToken ct) =>
        Ok(await productos.ProductosAsync(false, categoriaId, buscar, ct));

    [Authorize(Roles = "Administrador")]
    [HttpGet("administracion")]
    public async Task<IActionResult> Administracion(CancellationToken ct) =>
        Ok(await productos.ProductosAsync(true, null, null, ct));

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        var producto = await productos.ProductoAsync(id, false, ct);
        return producto is null ? NotFound() : Ok(producto);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear(ProductoSolicitud solicitud, CancellationToken ct)
    {
        var (resultado, item) = await productos.GuardarProductoAsync(null, solicitud, ct);
        return resultado == ResultadoCatalogo.Ok
            ? CreatedAtAction(nameof(Obtener), new { id = item!.Id }, item)
            : BadRequest(new { mensaje = "Selecciona una categoría válida." });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, ProductoSolicitud solicitud, CancellationToken ct)
    {
        var (resultado, item) = await productos.GuardarProductoAsync(id, solicitud, ct);
        return resultado switch
        {
            ResultadoCatalogo.Ok => Ok(item),
            ResultadoCatalogo.NoExiste => NotFound(),
            _ => BadRequest(new { mensaje = "Selecciona una categoría válida." })
        };
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct) =>
        await productos.DesactivarProductoAsync(id, ct) ? NoContent() : NotFound();
}
