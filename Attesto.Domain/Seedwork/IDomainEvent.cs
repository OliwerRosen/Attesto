namespace Attesto.Domain.Seedwork;
public interface IDomainEvent
{
    DateTime OccuredOn { get; }
}
