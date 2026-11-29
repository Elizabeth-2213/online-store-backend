using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.DTOs;
using online_store_backend.Services;

namespace online_store_backend.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController(CatalogoService catalogo) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) =>
        Ok(await catalogo.CategoriasAsync(false, ct));

    [Authorize(Roles = "Administrador")]
    [HttpGet("administracion")]
    public async Task<IActionResult> Administracion(CancellationToken ct) =>
        Ok(await catalogo.CategoriasAsync(true, ct));

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear(CategoriaSolicitud solicitud, CancellationToken ct)
    {
        var (resultado, item) = await catalogo.GuardarCategoriaAsync(null, solicitud, ct);
        return resultado == ResultadoCatalogo.Ok
            ? StatusCode(StatusCodes.Status201Created, item)
            : Conflict(new { mensaje = "Ya existe una categoría con ese nombre." });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, CategoriaSolicitud solicitud, CancellationToken ct)
    {
        var (resultado, item) = await catalogo.GuardarCategoriaAsync(id, solicitud, ct);
        return resultado switch
        {
            ResultadoCatalogo.Ok => Ok(item),
            ResultadoCatalogo.NoExiste => NotFound(),
            _ => Conflict(new { mensaje = "Ya existe una categoría con ese nombre." })
        };
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Desactivar(int id, CancellationToken ct) =>
        await catalogo.DesactivarCategoriaAsync(id, ct) ? NoContent() : NotFound();
}
