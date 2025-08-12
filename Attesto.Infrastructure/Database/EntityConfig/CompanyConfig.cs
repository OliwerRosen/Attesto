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

        // Concurrency (provider-neutral)
        b.Property(x => x.Version).IsConcurrencyToken().HasDefaultValue(1L);

        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Slug).IsRequired().HasMaxLength(100);
        b.HasIndex(x => x.Slug).IsUnique();

        b.Property(x => x.InboxEmail).IsRequired().HasMaxLength(320);
        b.HasIndex(x => x.InboxEmail).IsUnique();

        // Value object mapped as owned type (same table)
        b.OwnsOne(x => x.OrgNumber, owned =>
        {
            owned.Property(p => p.Value)
                 .HasColumnName("OrgNumber")
                 .IsRequired()
                 .HasMaxLength(20);
        });

        // (Optional) if you expose navs to members/invitations later you can configure them here
    }
}
