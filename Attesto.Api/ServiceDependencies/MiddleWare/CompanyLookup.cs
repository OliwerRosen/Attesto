using Attesto.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Attesto.Api.ServiceDependencies.MiddleWare;

public sealed class CompanyLookup : ICompanyLookup
{
    private readonly AttestoDbContext _db;
    public CompanyLookup(AttestoDbContext db) => _db = db;

    public Task<Guid?> ResolveIdBySlugAsync(string slug, CancellationToken ct) =>
        _db.Companies
           .Where(c => c.Slug == slug)
           .Select(c => (Guid?)c.Id)
           .FirstOrDefaultAsync(ct);
}
