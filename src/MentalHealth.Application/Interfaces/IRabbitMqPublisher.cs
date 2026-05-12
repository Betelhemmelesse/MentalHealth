namespace MentalHealth.Application.Interfaces;

/// <summary>
/// Phase 2 AI / notification fan-out hooks. Infrastructure provides a resilient publisher later.
/// </summary>
public interface IRabbitMqPublisher
{
    Task PublishAsync(string routingKey, object payload, CancellationToken cancellationToken = default);
}
