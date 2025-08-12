using Attesto.Domain.Aggregates.RoleAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using Attesto.Domain.Aggregates.CompanyAggregate;

namespace Attesto.Infrastructure.Database.EntityConfig;

public sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> b)
    {
        b.ToTable("Roles");
        b.HasOne<Company>()
         .WithMany()
         .HasForeignKey(r => r.CompanyId)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasKey(x => x.Id);

        b.Property(x => x.Version).IsConcurrencyToken().HasDefaultValue(1L);

        b.Property(x => x.CompanyId).IsRequired();
        b.Property(x => x.Name).IsRequired().HasMaxLength(100);

        b.HasIndex(x => new { x.CompanyId, x.Name }).IsUnique();

        // Map permissions (HashSet<string>) to JSON
        var toJson = new ValueConverter<HashSet<string>, string>(
            v => JsonSerializer.Serialize(v, (JsonSerializerOptions?)null),
            v => JsonSerializer.Deserialize<HashSet<string>>(v, (JsonSerializerOptions?)null)
                 ?? new(StringComparer.OrdinalIgnoreCase)
        );
        var comparer = new ValueComparer<HashSet<string>>(
            (a, c) => a.SetEquals(c),
            v => v.Aggregate(0, (acc, x) => HashCode.Combine(acc, StringComparer.OrdinalIgnoreCase.GetHashCode(x))),
            v => new HashSet<string>(v, StringComparer.OrdinalIgnoreCase)
        );

        b.Property(typeof(HashSet<string>), "_permissions")
         .HasColumnName("PermissionsJson")
         .HasConversion(toJson)
         .Metadata.SetValueComparer(comparer);
    }
}
