using Attesto.Domain.Aggregates.CompanyAggregate.Enums;
using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.CompanyAggregate;
public sealed class Membership : Entity
{
    public Guid CompanyId { get; }
    public Guid UserId { get; }
    public MembershipStatus Status { get; private set; }
    public bool IsAdmin { get; set; }
    private readonly HashSet<Guid> _roles = new();
    public void AssignRole(Guid roleId) { }
    public void RevokeRole(Guid roleId) { }
}
