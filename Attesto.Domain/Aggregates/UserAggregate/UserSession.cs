using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.UserAggregate;
public class UserSession : Entity
{
    public Guid UserId { get; set; }
    public byte[] TokenHash { get; private set; }
    public DateTimeOffset IssuedAt { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public string? DeviceInfo { get; private set; }
    public string? Ip { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
}
