using MentalHealth.Domain.Interfaces;

namespace MentalHealth.Domain.Events;

/// <summary>
/// Phase 2: drive affirmation/audio recommendations via integrations.
/// </summary>
public sealed record MoodLoggedEvent(Guid MoodLogId, Guid PatientId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
