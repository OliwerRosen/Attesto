using Attesto.Domain.Aggregates.CompanyAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attesto.Infrastructure.Database.EntityConfig;
public sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> b)
    {
        b.ToTable("Companies");
        b.HasKey(x => x.Id);

        b.Property(x => x.RowVersion).IsRowVersion();

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Slug).IsRequired().HasMaxLength(100);
        b.HasIndex(x => x.Slug).IsUnique();

        b.Property(x => x.OrgNumber).IsRequired().HasMaxLength(20);

        b.Property(x => x.InboxEmail).IsRequired().HasMaxLength(320);
        b.HasIndex(x => x.InboxEmail).IsUnique();
    }
}
