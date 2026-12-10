using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BibliotecaFerreras.API.Auth;

public interface IGeneradorJwt
{
    /// <summary>Genera el token para un usuario del seed.</summary>
    string Generar(string usuario, string rol);
}

public class GeneradorJwt : IGeneradorJwt
{
    private readonly JwtConfig _config;

    public GeneradorJwt(IOptions<JwtConfig> config)
    {
        _config = config.Value;
    }

    public string Generar(string usuario, string rol)
    {
        var clave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config.Clave));
        var credenciales = new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);

        var ahora = DateTime.UtcNow;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario),
            // ClaimTypes.Name se serializa como "unique_name" y en la lectura
            // vuelve a ClaimTypes.Name: añadirlo a mano duplicaria el claim.
            new Claim(ClaimTypes.Name, usuario),
            new Claim(ClaimTypes.Role, rol),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _config.Issuer,
            audience: _config.Audience,
            claims: claims,
            notBefore: ahora,
            expires: ahora.AddMinutes(_config.DuracionMinutos),
            signingCredentials: credenciales);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
