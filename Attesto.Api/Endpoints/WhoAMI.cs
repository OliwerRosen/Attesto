using Attesto.Domain.Aggregates.UserAggregate;
using FastEndpoints;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Attesto.Api.Endpoints;

public sealed class WhoAmI : EndpointWithoutRequest<object>
{
    public override void Configure()
    {
        Get("/debug/me");
        Options(o => o.RequireAuthorization());
    }

    public override Task HandleAsync(CancellationToken ct)
    {
        string? sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                     ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.FindFirst("sub")?.Value;

        var cid = User.FindFirst("cid")?.Value;
        var roles = User.FindAll("roles").Select(c => c.Value).ToArray();
        var perms = User.FindAll("perms").Select(c => c.Value).ToArray();

        return HttpContext.Response.WriteAsJsonAsync(new { sub, cid, roles, perms }, ct);
    }
}
