namespace Attesto.Domain.Seedwork;
public abstract class Entity : TimeStamp
{
    Guid _Id;
    public virtual Guid Id
    {
        get { return _Id; }
        protected set { _Id = value; }
    }

    public byte[] RowVersion { get; private set; } = default!;

    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }
    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
    public bool IsTransient()
    {
        return Id == default;
    }
    public void UpdateLastModified()
    {
        LastModified = DateTimeOffset.UtcNow;
    }
}