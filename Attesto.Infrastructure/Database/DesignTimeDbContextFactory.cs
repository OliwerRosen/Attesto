using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Attesto.Infrastructure.Database;
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AttestoDbContext>
{
    public AttestoDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<AttestoDbContext>()
            .UseNpgsql("Server=(localdb)\\mssqllocaldb;Database=Attesto;Trusted_Connection=True;")
            .Options;

        var provider = new DummyProvider(); // no tenant filter at design-time
        return new AttestoDbContext(options, provider);
    }

    private sealed class DummyProvider : ICurrentCompanyProvider
    {
        public Guid? CompanyId => null;
        public bool IsPlatformAdmin => true;
    }
}
