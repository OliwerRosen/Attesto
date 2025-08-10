namespace Attesto.Domain.Aggregates.RoleAggregate.Static;
public interface IPermissionCatalog
{
    bool Exists(string key);
    IReadOnlyCollection<string> All { get; }
}
