using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace api.Auth;

/// <summary>
/// Creates signed JWT tokens embedding user identity, <b>roles</b>, and <b>permissions</b>.
/// </summary>
public sealed class TokenService(IConfiguration config)
{
    private readonly IConfiguration _config = config;

    /// <summary>
    /// Generates a JWT for <paramref name="username"/>, including <paramref name="roles"/> and <paramref name="perms"/>.
    /// </summary>
    public string Create(string username, IEnumerable<string> roles, IEnumerable<string> perms)
    {
        var issuer = _config["Auth:Issuer"]!;
        var audience = _config["Auth:Audience"]!;
        var hours = int.TryParse(_config["Auth:TokenHours"], out var h) ? h : 8;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Auth:JwtSigningKey"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim> { new(ClaimTypes.Name, username) };
        claims.AddRange(roles.Distinct().Select(r => new Claim(ClaimTypes.Role, r)));
        claims.AddRange(perms.Distinct().Select(p => new Claim("perm", p)));

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddHours(hours),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}