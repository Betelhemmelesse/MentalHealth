using MentalHealth.Domain.Interfaces;

namespace MentalHealth.Domain.Events;

/// <summary>
/// Raised when a session moves to Completed. Downstream orchestration creates a Payment in the same unit of work.
/// </summary>
public sealed record SessionCompletedEvent(Guid SessionId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
