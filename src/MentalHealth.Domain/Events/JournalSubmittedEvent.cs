using MentalHealth.Domain.Interfaces;

namespace MentalHealth.Domain.Events;

/// <summary>
/// Phase 2: enqueue RabbitMQ distress scanning job.
/// </summary>
public sealed record JournalSubmittedEvent(Guid JournalEntryId, Guid PatientId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
