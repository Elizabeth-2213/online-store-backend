using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using online_store_backend.DTOs;
using online_store_backend.Services;

namespace online_store_backend.Controllers;

[ApiController]
[Route("api/auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class AuthController(IAuthService auth) : ControllerBase
{
    private int UsuarioId => int.Parse(
        User.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);

    [Authorize(Policy = "UsuarioIdentificado")]
    [HttpGet("perfil")]
    public async Task<IActionResult> Perfil(CancellationToken cancellationToken)
    {
        var perfil = await auth.PerfilAsync(UsuarioId, cancellationToken);
        return perfil is null ? NotFound() : Ok(perfil);
    }

    [Authorize(Policy = "UsuarioIdentificado")]
    [HttpPut("perfil")]
    public async Task<IActionResult> EditarPerfil(
        PerfilSolicitud solicitud, CancellationToken cancellationToken)
    {
        var (perfil, duplicado) = await auth.EditarPerfilAsync(UsuarioId, solicitud, cancellationToken);
        if (duplicado)
            return Conflict(new { mensaje = "Ese correo ya está registrado." });

        return perfil is null ? NotFound() : Ok(perfil);
    }

    [AllowAnonymous]
    [HttpPost("registro")]
    public async Task<ActionResult<UsuarioSesionDto>> Registrar(
        RegistroDto solicitud, CancellationToken cancellationToken)
    {
        var usuario = await auth.RegistrarAsync(solicitud, cancellationToken);
        if (usuario is null)
            return Conflict(new { mensaje = "Ya existe una cuenta con ese correo electrónico." });

        return StatusCode(StatusCodes.Status201Created, usuario);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<SesionDto>> Login(LoginDto solicitud, CancellationToken cancellationToken)
    {
        var sesion = await auth.IniciarSesionAsync(solicitud, cancellationToken);
        if (sesion is null)
            return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });

        return Ok(sesion);
    }
}
