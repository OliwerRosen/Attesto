namespace Attesto.Api.Endpoints;

using Attesto.Api.ServiceDependencies.MiddleWare;
using Attesto.Infrastructure.Database;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

public sealed class DevTokenEndpoint : Endpoint<DevTokenRequest, DevTokenResponse>
{
    private readonly JwtService _jwt;
    private readonly AttestoDbContext _db;
    public DevTokenEndpoint(JwtService jwt, AttestoDbContext db) => (_jwt, _db) = (jwt, db);

    public override void Configure()
    {
        Post("/dev/token");
        AllowAnonymous();
    }

    public override async Task HandleAsync(DevTokenRequest req, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == req.UserId, ct);
        if (user is null) { await HttpContext.Response.WriteAsJsonAsync(new { error = "user-not-found" }, ct); return; }

        string token = _jwt.CreateToken(user, req.CompanyId, roles: null, perms: null);
        await HttpContext.Response.WriteAsJsonAsync(new DevTokenResponse(token), ct);
    }
}

public sealed record DevTokenRequest(Guid UserId, Guid? CompanyId);
public sealed record DevTokenResponse(string AccessToken);