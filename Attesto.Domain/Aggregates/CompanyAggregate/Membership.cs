using Attesto.Domain.Aggregates.CompanyAggregate.Enums;
using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.CompanyAggregate;
public sealed class Membership : Entity
{
    public Guid CompanyId { get; private set; }
    public Guid UserId { get; private set; }
    public MembershipStatus Status { get; private set; } = MembershipStatus.Active;
    public bool IsAdmin { get; private set; }
    private readonly HashSet<Guid> _roles = new();
    public IReadOnlyCollection<Guid> RoleIds => _roles;

    public Membership()
    {
    }

    public Membership(Guid companyId, Guid userId, MembershipStatus status, bool isAdmin = false)
    {
        CompanyId = companyId;
        UserId = userId;
        Status = status;
        IsAdmin = isAdmin;
    }

    public void AssignRole(Guid roleId) => _roles.Add(roleId);
    public void RevokeRole(Guid roleId) => _roles.Remove(roleId);
}
