using MentalHealth.Application.Interfaces;

namespace MentalHealth.Infrastructure.Messaging;

public sealed class RabbitMqPublisher : IRabbitMqPublisher
{
    public Task PublishAsync(string routingKey, object payload, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(routingKey);
        ArgumentNullException.ThrowIfNull(payload);

        // Phase 2: replace with MassTransit / Raw RabbitMQ client wiring.
        return Task.CompletedTask;
    }
}
