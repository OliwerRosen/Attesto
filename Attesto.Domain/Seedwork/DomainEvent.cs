namespace Attesto.Domain.Seedwork;
public abstract class DomainEvent : IDomainEvent
{
    public DateTime OccuredOn { get; protected set; } = DateTime.UtcNow;
}