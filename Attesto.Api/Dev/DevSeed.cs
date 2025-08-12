using Attesto.Domain.Aggregates.CompanyAggregate.Enums;
using Attesto.Domain.Aggregates.CompanyAggregate;
using Attesto.Domain.Aggregates.RoleAggregate.Static;
using Attesto.Domain.Aggregates.RoleAggregate;
using Attesto.Domain.Aggregates.UserAggregate;
using Attesto.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Attesto.Domain.Seedwork;
using System.Reflection;

namespace Attesto.Api.Dev;

public static class DevSeed
{
    static void SetId(Entity e, Guid id)
        => typeof(Entity).GetProperty("Id", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public)!.SetValue(e, id);

    public static async Task EnsureSeededAsync(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AttestoDbContext>();

        // Companies: get-or-create by slug
        var acme = await db.Companies.SingleOrDefaultAsync(c => c.Slug == "acme");
        if (acme is null)
        {
            acme = new Company("Acme AB", "acme", true, "556677-8899", "acme-inbox@local");
            db.Companies.Add(acme);
        }
        var globex = await db.Companies.SingleOrDefaultAsync(c => c.Slug == "globex");
        if (globex is null)
        {
            globex = new Company("Globex AB", "globex", true, "112233-4455", "globex-inbox@local");
            db.Companies.Add(globex);
        }

        // Users: keep a stable dev user id you already reference in /dev/token
        var aliceId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        var alice = await db.Users.SingleOrDefaultAsync(u => u.Id == aliceId || u.PrimaryEmail == "alice@example.com");
        if (alice is null)
        {
            alice = new User();
            typeof(User).GetProperty(nameof(User.PrimaryEmail))!.SetValue(alice, "alice@example.com");
            SetId(alice, aliceId);
            db.Users.Add(alice);
        }

        // Save once so everything is tracked and has IDs (EF already set Guid ids client-side)
        await db.SaveChangesAsync();

        var acmeId = acme.Id;
        var globexId = globex.Id;

        // Roles
        var catalog = new InMemoryPermissionCatalog();
        async Task<Role> EnsureRoleAsync(Guid companyId, string name, params string[] perms)
        {
            var role = await db.Roles.SingleOrDefaultAsync(r => r.CompanyId == companyId && r.Name == name);
            if (role is null)
            {
                role = new Role { CompanyId = companyId, Name = name };
                role.SetPermissions(perms, catalog);
                db.Roles.Add(role);
                await db.SaveChangesAsync();
            }
            return role;
        }

        var acmeRole = await EnsureRoleAsync(acmeId, "Finance", PermissionKeys.InvoiceView, PermissionKeys.WorkflowApprove);
        var globexRole = await EnsureRoleAsync(globexId, "Finance", PermissionKeys.InvoiceView);

        // Memberships
        async Task EnsureMemberAsync(Guid companyId, Guid userId, Role role, bool isAdmin = false)
        {
            var m = await db.Memberships.SingleOrDefaultAsync(x => x.CompanyId == companyId && x.UserId == userId);
            if (m is null)
            {
                m = new Membership(companyId, userId, MembershipStatus.Active, isAdmin);
                m.AssignRole(role.Id);
                db.Memberships.Add(m);
            }
            else
            {
                m.AssignRole(role.Id); // HashSet makes it idempotent
            }
        }

        await EnsureMemberAsync(acmeId, aliceId, acmeRole);
        await EnsureMemberAsync(globexId, aliceId, globexRole);

        await db.SaveChangesAsync();
    }
}

