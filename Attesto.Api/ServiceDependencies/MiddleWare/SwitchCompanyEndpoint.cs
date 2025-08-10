using Attesto.Domain.Aggregates.CompanyAggregate.Enums;
using Attesto.Domain.Aggregates.UserAggregate;
using Attesto.Infrastructure.Database;
using FastEndpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;



namespace Attesto.Api.ServiceDependencies.MiddleWare;
public sealed class SwitchCompanyEndpoint : Endpoint<SwitchCompanyRequest, SwitchCompanyResponse>
{
    private readonly JwtService _jwt;
    private readonly AttestoDbContext _db;
    public SwitchCompanyEndpoint(JwtService jwt, AttestoDbContext db)
    => (_jwt, _db) = (jwt, db);
    public override void Configure()
    {
        Post("/auth/switch-company/{companyId:guid}");
        // require auth but not tenant yet
        Options(o => o.RequireAuthorization());
    }

    public override async Task HandleAsync(SwitchCompanyRequest req, CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirstValue(JwtRegisteredClaimNames.Sub)!);

        var member = await _db.Memberships
            .Where(m => m.CompanyId == req.CompanyId && m.UserId == userId && m.Status == MembershipStatus.Active)
            .FirstOrDefaultAsync(ct);

        if (member is null)
        {
            await HttpContext.Response.SendForbiddenAsync(ct);
            return;
        }

        var roles = await _db.Roles
            .Where(r => r.CompanyId == req.CompanyId && member.RoleIds.Contains(r.Id)) // adjust to your model
            .Select(r => r.Name)
            .ToListAsync(ct);

        var user = await _db.Users.FirstAsync(u => u.Id == userId, ct);

        var token = _jwt.CreateToken(
            user: user,
            companyId: req.CompanyId,
            roles: roles,     // or compute perms instead
            perms: null
        );
        var response = new SwitchCompanyResponse { AccessToken = token };

        await HttpContext.Response.WriteAsJsonAsync(
    new SwitchCompanyResponse { AccessToken = token }, ct); // 200 OK
    }
}

public sealed record SwitchCompanyRequest(Guid CompanyId);
public sealed record SwitchCompanyResponse { public string AccessToken { get; init; } = default!; }
