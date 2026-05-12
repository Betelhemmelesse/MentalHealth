using MentalHealth.Domain.Interfaces;

namespace MentalHealth.Application.Interfaces;

public interface IDomainEventsDispatcher
{
    Task DispatchAsync(IReadOnlyCollection<IDomainEvent> events, CancellationToken cancellationToken = default);
}
