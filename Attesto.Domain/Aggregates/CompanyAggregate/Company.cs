using Attesto.Domain.Aggregates.CompanyAggregate;
using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.Company;
public sealed class Company : Entity
{
    public string Name { get; private set; }
    public string Slug { get; private set; }
    public bool IsActive { get; private set; }
    public OrgNumber OrgNumber { get; set; }
    private readonly List<Membership> _members = new();
    private readonly List<Invitation> _invitations = new();
    public string InboxEmail { get; private set; } = default!;

    public Membership AddMember(Guid userId, bool isAdmin = false) 
    {
        return new Membership();
    }
    public void SuspendMember(Guid userId) { }
    public Invitation Invite(string email, IEnumerable<Guid> roleIds, DateTimeOffset expiresAt) 
    { 
        return new Invitation();
    }
    public Membership AcceptInvitation(string token, Guid userId) {  return null; }

}
