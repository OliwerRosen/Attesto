using Attesto.Api.ServiceDependencies.MiddleWare;
using Attesto.Domain.Aggregates.CompanyAggregate.Enums;
using Attesto.Infrastructure.Database;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

public sealed class SwitchCompanyEndpoint : EndpointWithoutRequest<SwitchCompanyResponse>
{
    private readonly JwtService _jwt;
    private readonly AttestoDbContext _db;
    public SwitchCompanyEndpoint(JwtService jwt, AttestoDbContext db) => (_jwt, _db) = (jwt, db);

    public override void Configure()
    {
        Post("/auth/switch-company/{companyId:guid}");
        Options(o => o.RequireAuthorization());
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var companyId = Route<Guid>("companyId");

        // be tolerant about claim type & nulls
        string? sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                     ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
                     ?? User.FindFirst("sub")?.Value;

        if (!Guid.TryParse(sub, out var userId))
        {
            HttpContext.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await HttpContext.Response.WriteAsJsonAsync(new { error = "invalid-token-no-sub" }, ct);
            return;
        }

        var member = await _db.Memberships
            .AsNoTracking()
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(m => m.CompanyId == companyId &&
                                      m.UserId == userId &&
                                      m.Status == MembershipStatus.Active, ct);

        if (member is null)
        {
            HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
            await HttpContext.Response.WriteAsJsonAsync(new { error = "not-a-member" }, ct);
            return;
        }

        var roles = await _db.Roles
            .Where(r => r.CompanyId == companyId && member.RoleIds.Contains(r.Id))
            .Select(r => r.Name)
            .ToListAsync(ct);

        var user = await _db.Users.FirstAsync(u => u.Id == userId, ct);

        var token = _jwt.CreateToken(user: user, companyId: companyId, roles: roles, perms: null);
        await HttpContext.Response.WriteAsJsonAsync(new SwitchCompanyResponse { AccessToken = token }, ct);
    }
}

public sealed record SwitchCompanyResponse { public string AccessToken { get; init; } = default!; }
