using Attesto.Domain.Seedwork;

namespace Attesto.Domain.Aggregates.UserAggregate;
public sealed class User : Entity
{
    public bool IsPlatformAdmin { get; private set; }
    public string PrimaryEmail { get; private set; }
    public string? PasswordHash { get; private set; }
    private readonly List<UserLogin> _logins  = new();
    private readonly List<UserSession> _sessions = new();
}
