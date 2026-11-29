using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using online_store_backend.DTOs;
using online_store_backend.Models;
using online_store_backend.Repositories;

namespace online_store_backend.Services;

public class AuthService(
    IUsuarioAuthRepository usuarios,
    IPasswordHasher<Usuario> passwords,
    IOptionsMonitor<JwtBearerOptions> jwtOptions) : IAuthService
{
    public async Task<UsuarioSesionDto?> RegistrarAsync(RegistroDto solicitud, CancellationToken cancellationToken)
    {
        var usuario = new Usuario
        {
            Nombre = solicitud.Nombre.Trim(),
            Apellidos = solicitud.Apellidos.Trim(),
            Correo = NormalizarCorreo(solicitud.Email),
            Telefono = solicitud.Telefono.Trim(),
            Rol = "Cliente"
        };
        usuario.PasswordHash = passwords.HashPassword(usuario, solicitud.Password);

        return await usuarios.RegistrarAsync(usuario, cancellationToken) ? UsuarioSesionDto.Desde(usuario) : null;
    }

    public async Task<SesionDto?> IniciarSesionAsync(LoginDto solicitud, CancellationToken cancellationToken)
    {
        var usuario = await usuarios.BuscarParaLoginAsync(NormalizarCorreo(solicitud.Email), cancellationToken);
        if (usuario?.PasswordHash is not { Length: > 0 } hash ||
            passwords.VerifyHashedPassword(usuario, hash, solicitud.Password) == PasswordVerificationResult.Failed)
        {
            return null;
        }

        var parametros = jwtOptions.Get(JwtBearerDefaults.AuthenticationScheme).TokenValidationParameters;
        var signingKey = parametros.IssuerSigningKey ??
            throw new InvalidOperationException("Falta configurar Jwt:Key para emitir tokens.");
        var ahora = DateTime.UtcNow;
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString(CultureInfo.InvariantCulture)),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
            new Claim("role", usuario.Rol)
        };

        var token = new JwtSecurityToken(
            issuer: parametros.ValidIssuer,
            audience: parametros.ValidAudience,
            claims: claims,
            notBefore: ahora,
            expires: ahora.AddMinutes(30),
            signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256));

        return new SesionDto(new JwtSecurityTokenHandler().WriteToken(token), UsuarioSesionDto.Desde(usuario));
    }

    private static string NormalizarCorreo(string correo) => correo.Trim().ToLowerInvariant();
}
