using Attesto.Domain.Aggregates.UserAggregate;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Attesto.Api.ServiceDependencies.MiddleWare;
public sealed class JwtService
{
    private readonly SigningCredentials _creds;
    private readonly string _issuer;
    private readonly string _audience;

    public JwtService(string issuer, string audience, SymmetricSecurityKey key)
    {
        _issuer = issuer; _audience = audience;
        _creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
    }

    public string CreateToken(User user, Guid? companyId, IEnumerable<string>? roles = null, IEnumerable<string>? perms = null, TimeSpan? ttl = null)
    {
        var now = DateTimeOffset.UtcNow;
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, now.ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
        };

        if (companyId is Guid cid) claims.Add(new("cid", cid.ToString()));
        if (user.IsPlatformAdmin) claims.Add(new("plat", "admin"));

        if (roles != null)
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        if (perms != null)
            claims.Add(new("perms", string.Join(' ', perms))); // space-delimited to avoid token bloat

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: (now + (ttl ?? TimeSpan.FromMinutes(15))).UtcDateTime,
            signingCredentials: _creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
