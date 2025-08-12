using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Attesto.Infrastructure.Database;
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AttestoDbContext>
{
    public AttestoDbContext CreateDbContext(string[] args)
    {
        var cs = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                 ?? throw new InvalidOperationException(
                      "Set env var ConnectionStrings__DefaultConnection when running dotnet-ef.");

        var opts = new DbContextOptionsBuilder<AttestoDbContext>()
            .UseNpgsql(cs)
            .Options;

        return new AttestoDbContext(opts, new DesignTimeCompanyProvider());
    }

    private sealed class DesignTimeCompanyProvider : ICurrentCompanyProvider
    {
        public Guid? CompanyId => null; // disables tenant filter during migrations
        public bool IsPlatformAdmin => true;
    }
}
