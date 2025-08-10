using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.UserAggregate;
public class UserLogin : Entity
{
    public Guid UserId { get; set; }
    public string Provider { get; set; }
    public string ProviderSubjectId { get; set; }
    public string? ProviderEmail { get; set; }

}
