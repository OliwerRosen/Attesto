using Attesto.Domain.Aggregates.CompanyAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Attesto.Infrastructure.Database.EntityConfig;

public sealed class InvitationConfiguration : IEntityTypeConfiguration<Invitation>
{
    public void Configure(EntityTypeBuilder<Invitation> b)
    {
        b.ToTable("Invitations");
        b.HasKey(x => x.Id);

        b.Property(x => x.Version).IsConcurrencyToken().HasDefaultValue(1L);

        b.Property(x => x.CompanyId).IsRequired();
        b.Property(x => x.Email).IsRequired().HasMaxLength(320);
        b.Property(x => x.Token).IsRequired().HasMaxLength(64);
        b.HasIndex(x => x.Token).IsUnique();

        b.Property(x => x.Status).HasConversion<byte>();
        b.Property(x => x.ExpiresAt).IsRequired();

        // Map private List<Guid> _intendedRoles to JSON
        var toJson = new ValueConverter<List<Guid>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<List<Guid>>(v, (JsonSerializerOptions?)null) ?? new()
        );
        var comparer = new ValueComparer<List<Guid>>(
            (a, c) => a.SequenceEqual(c),
            v => v.Aggregate(0, (acc, x) => HashCode.Combine(acc, x.GetHashCode())),
            v => new List<Guid>(v)
        );

        b.Property(typeof(List<Guid>), "_intendedRoles")
         .HasColumnName("IntendedRoleIdsJson")
         .HasConversion(toJson)
         .Metadata.SetValueComparer(comparer);
    }
}
