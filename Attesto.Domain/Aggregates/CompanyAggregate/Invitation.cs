using Attesto.Domain.Aggregates.CompanyAggregate.Enums;
using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.CompanyAggregate;
public sealed class Invitation :Entity
{
    public Guid CompanyId { get; set; }
    public string Email { get; }
    public string Token { get; }
    public DateTimeOffset ExpiresAt { get; }
    public InvitationStatus Status { get; private set; }
    public IReadOnlyCollection<Guid> IntendedRoles { get; }
}
