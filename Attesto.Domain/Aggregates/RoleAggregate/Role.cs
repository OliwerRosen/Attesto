using Attesto.Domain.Aggregates.RoleAggregate.Static;
using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.RoleAggregate;
public sealed class Role : Entity
{
    public Guid CompanyId { get; set; }
    public string Name { get; set; }
    private readonly HashSet<string> _permissions = new();
    public IReadOnlyCollection<string> Permissions => _permissions;
    public void SetPermissions(IEnumerable<string> permissions, IPermissionCatalog catalog) {
        {
            _permissions.Clear();
            foreach (var p in permissions)
            {
                if (!catalog.Exists(p))
                    throw new Exception($"Unknown permission: {p}");
                _permissions.Add(p);
            }
        }
    }
}
