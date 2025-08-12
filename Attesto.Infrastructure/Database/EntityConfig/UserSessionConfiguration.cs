using Attesto.Domain.Aggregates.UserAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attesto.Infrastructure.Database.EntityConfig;

public sealed class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> b)
    {
        b.ToTable("UserSessions");
        b.HasKey(x => x.Id);

        b.Property(x => x.Version).IsConcurrencyToken().HasDefaultValue(1L);

        b.Property(x => x.UserId).IsRequired();
        b.Property(x => x.TokenHash).IsRequired();
        b.Property(x => x.IssuedAt).IsRequired();
        b.Property(x => x.ExpiresAt).IsRequired();

        b.Property(x => x.DeviceInfo).HasMaxLength(200);
        b.Property(x => x.Ip).HasMaxLength(64);

        b.HasIndex(x => x.ExpiresAt); // cleanup
    }
}
