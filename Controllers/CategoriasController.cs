using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.DTOs;
using online_store_backend.Services;

namespace online_store_backend.Controllers;

[ApiController]
[Route("api/categorias")]
public class CategoriasController(ICategoriaService categorias) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Listar(CancellationToken ct) =>
        Ok(await categorias.CategoriasAsync(false, ct));

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obtener(int id, CancellationToken ct)
    {
        var categoria = await categorias.ObtenerActivaAsync(id, ct);
        return categoria is null ? NotFound() : Ok(categoria);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("administracion")]
    public async Task<IActionResult> Administracion(CancellationToken ct) =>
        Ok(await categorias.CategoriasAsync(true, ct));

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Crear(CategoriaSolicitud solicitud, CancellationToken ct)
    {
        var (resultado, item) = await categorias.GuardarCategoriaAsync(null, solicitud, ct);
        return resultado == ResultadoCatalogo.Ok
            ? StatusCode(StatusCodes.Status201Created, item)
            : Conflict(new { mensaje = "Ya existe una categoría con ese nombre." });
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, CategoriaSolicitud solicitud, CancellationToken ct)
    {
        var (resultado, item) = await categorias.GuardarCategoriaAsync(id, solicitud, ct);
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
        await categorias.DesactivarCategoriaAsync(id, ct) ? NoContent() : NotFound();
}
