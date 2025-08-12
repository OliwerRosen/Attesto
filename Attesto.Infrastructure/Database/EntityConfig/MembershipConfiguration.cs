using Attesto.Domain.Aggregates.CompanyAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Attesto.Domain.Aggregates.UserAggregate;

namespace Attesto.Infrastructure.Database.EntityConfig;

public sealed class MembershipConfiguration : IEntityTypeConfiguration<Membership>
{
    public void Configure(EntityTypeBuilder<Membership> b)
    {
        b.ToTable("Memberships");
        b.HasKey(x => x.Id);

        b.HasOne<Company>()
         .WithMany()
         .HasForeignKey(m => m.CompanyId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasOne<User>()
         .WithMany()
         .HasForeignKey(m => m.UserId)
         .OnDelete(DeleteBehavior.Cascade);

        b.Property(x => x.Version).IsConcurrencyToken().HasDefaultValue(1L);

        b.Property(x => x.CompanyId).IsRequired();
        b.Property(x => x.UserId).IsRequired();
        b.Property(x => x.Status).HasConversion<byte>();
        b.Property(x => x.IsAdmin).IsRequired();

        // One membership per (Company, User)
        b.HasIndex(x => new { x.CompanyId, x.UserId }).IsUnique();

        // Map private HashSet<Guid> _roles to JSON (fast MVP)
        var toJson = new ValueConverter<HashSet<Guid>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<HashSet<Guid>>(v, (JsonSerializerOptions?)null) ?? new()
        );
        var comparer = new ValueComparer<HashSet<Guid>>(
            (a, c) => a.SetEquals(c),
            v => v.Aggregate(0, (acc, x) => HashCode.Combine(acc, x.GetHashCode())),
            v => new HashSet<Guid>(v)
        );

        b.Property(typeof(HashSet<Guid>), "_roles")
         .HasColumnName("RoleIdsJson")
         .HasConversion(toJson)
         .Metadata.SetValueComparer(comparer);
    }
}
