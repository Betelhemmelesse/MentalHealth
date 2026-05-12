namespace MentalHealth.Domain.Interfaces;

public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}
