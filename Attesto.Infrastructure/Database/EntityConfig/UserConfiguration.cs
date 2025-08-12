using Attesto.Domain.Aggregates.UserAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Attesto.Infrastructure.Database.EntityConfig;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.ToTable("Users");
        b.HasKey(x => x.Id);

        b.Property(x => x.Version).IsConcurrencyToken().HasDefaultValue(1L);

        b.Property(x => x.PrimaryEmail).IsRequired().HasMaxLength(320);
        b.HasIndex(x => x.PrimaryEmail).IsUnique();

        b.Property(x => x.IsPlatformAdmin).HasDefaultValue(false);
        b.Property(x => x.PasswordHash).HasMaxLength(512);

        // Optional: map private collections as navigations (field access)
        b.Metadata.FindNavigation("_logins")?.SetPropertyAccessMode(PropertyAccessMode.Field);
        b.Metadata.FindNavigation("_sessions")?.SetPropertyAccessMode(PropertyAccessMode.Field);

        b.HasMany<UserLogin>("_logins")
         .WithOne()
         .HasForeignKey(ul => ul.UserId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasMany<UserSession>("_sessions")
         .WithOne()
         .HasForeignKey(us => us.UserId)   // <-- add UserId to UserSession entity (see note below)
         .OnDelete(DeleteBehavior.Cascade);
    }
}
