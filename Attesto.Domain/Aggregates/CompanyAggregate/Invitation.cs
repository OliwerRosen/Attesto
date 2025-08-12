using Attesto.Domain.Aggregates.CompanyAggregate.Enums;
using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.CompanyAggregate;
public sealed class Invitation :Entity
{
    public Invitation()
    {
    }

    public Invitation(Guid companyId, string email, string token, DateTimeOffset expiresAt, IEnumerable<Guid> roles)
    {
        CompanyId = companyId;
        Email = email;
        Token = token;
        ExpiresAt = expiresAt;
        _intendedRoles.AddRange(roles);
    }

    public Guid CompanyId { get; set; }
    public string Email { get; private set; } = default!;
    public string Token { get; private set; } = default!;
    public DateTimeOffset ExpiresAt { get; private set; }
    public InvitationStatus Status { get; private set; }
    private readonly List<Guid> _intendedRoles = new();
    public IReadOnlyCollection<Guid> IntendedRoles => _intendedRoles;
}
