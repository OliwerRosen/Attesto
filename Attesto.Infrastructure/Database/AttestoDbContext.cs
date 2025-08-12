using Attesto.Domain.Aggregates.CompanyAggregate;
using Attesto.Domain.Aggregates.RoleAggregate;
using Attesto.Domain.Aggregates.UserAggregate;
using Attesto.Domain.Seedwork;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Attesto.Infrastructure.Database;

public interface ICurrentCompanyProvider
{
    Guid? CompanyId { get; }
}

public sealed class AttestoDbContext : DbContext
{
    private readonly ICurrentCompanyProvider _company;

    public AttestoDbContext(DbContextOptions<AttestoDbContext> options, ICurrentCompanyProvider company)
        : base(options) => _company = company;

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Membership> Memberships => Set<Membership>();
    public DbSet<Invitation> Invitations => Set<Invitation>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserLogin> UserLogins => Set<UserLogin>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        // Global tenant filter for company-scoped entities (NOT for User/Auth)
        modelBuilder.Entity<Company>().HasQueryFilter(e => _company.CompanyId == null || e.Id == _company.CompanyId);
        modelBuilder.Entity<Role>().HasQueryFilter(e => _company.CompanyId == null || e.CompanyId == _company.CompanyId);
        modelBuilder.Entity<Membership>().HasQueryFilter(e => _company.CompanyId == null || e.CompanyId == _company.CompanyId);
        modelBuilder.Entity<Invitation>().HasQueryFilter(e => _company.CompanyId == null || e.CompanyId == _company.CompanyId);

        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var e in ChangeTracker.Entries<TimeStamp>())
        {
            if (e.State == EntityState.Added)
            {
                e.Entity.Created = e.Entity.LastModified = now;
                // if the entity has Version and it's 0, set to 1
                var verProp = e.Property("Version");
                if (verProp != null && verProp.CurrentValue is long v && v == 0)
                    verProp.CurrentValue = 1L;
            }
            else if (e.State == EntityState.Modified)
            {
                e.Entity.LastModified = now;
                var verProp = e.Property("Version");
                if (verProp != null)
                {
                    var original = (long)verProp.OriginalValue!;
                    verProp.CurrentValue = original + 1L; // EF will WHERE ... Version = original
                }
            }
        }

        return base.SaveChangesAsync(ct);
    }
}

