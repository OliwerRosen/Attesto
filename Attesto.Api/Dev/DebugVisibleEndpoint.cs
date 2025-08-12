namespace Attesto.Api.Dev;

using Attesto.Infrastructure.Database;
using FastEndpoints;
using Microsoft.EntityFrameworkCore;

public sealed class DebugVisibleEndpoint : EndpointWithoutRequest<object>
{
    private readonly AttestoDbContext _db;
    public DebugVisibleEndpoint(AttestoDbContext db) => _db = db;

    public override void Configure()
    {
        Get("/debug/visible");
        Options(o => o.RequireAuthorization());
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var companies = await _db.Companies.Select(c => new { c.Id, c.Name, c.Slug }).ToListAsync(ct);
        var memberships = await _db.Memberships.Select(m => new { m.CompanyId, m.UserId, m.Status, m.IsAdmin }).ToListAsync(ct);
        var roles = await _db.Roles.Select(r => new { r.Id, r.CompanyId, r.Name }).ToListAsync(ct);
        await HttpContext.Response.WriteAsJsonAsync(new { companies, memberships, roles }, ct);
    }
}
