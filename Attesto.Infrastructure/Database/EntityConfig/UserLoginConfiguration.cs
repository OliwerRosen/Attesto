using Attesto.Domain.Aggregates.UserAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attesto.Infrastructure.Database.EntityConfig;

public sealed class UserLoginConfiguration : IEntityTypeConfiguration<UserLogin>
{
    public void Configure(EntityTypeBuilder<UserLogin> b)
    {
        b.ToTable("UserLogins");
        b.HasKey(x => x.Id);

        b.Property(x => x.Version).IsConcurrencyToken().HasDefaultValue(1L);

        b.Property(x => x.UserId).IsRequired();
        b.Property(x => x.Provider).IsRequired().HasMaxLength(50);
        b.Property(x => x.ProviderSubjectId).IsRequired().HasMaxLength(200);
        b.Property(x => x.ProviderEmail).HasMaxLength(320);

        b.HasIndex(x => new { x.Provider, x.ProviderSubjectId }).IsUnique();
    }
}
