using MentalHealth.Domain.Interfaces;

namespace MentalHealth.Domain.Events;

/// <summary>
/// Phase 2: escalate to emergency/contact flows.
/// </summary>
public sealed record HighRiskDetectedEvent(Guid PatientId, string SourceAggregate) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
