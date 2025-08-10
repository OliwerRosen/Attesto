
using Attesto.Domain.Aggregates.RoleAggregate.Static;

namespace Attesto.Domain.Aggregates.RoleAggregate;
public class InMemoryPermissionCatalog : IPermissionCatalog
{
    private static readonly HashSet<string> _all = new(StringComparer.OrdinalIgnoreCase)
    {
        PermissionKeys.InvoiceView,
        PermissionKeys.InvoiceEdit,
        PermissionKeys.PolicyPublish,
        PermissionKeys.WorkflowApprove
    };

    public bool Exists(string key) => _all.Contains(key);
    public IReadOnlyCollection<string> All => _all;
}
