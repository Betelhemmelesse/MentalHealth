using MentalHealth.Domain.Interfaces;

namespace MentalHealth.Domain.Events;

public sealed record AppointmentBookedEvent(Guid SessionId, Guid PatientId, Guid ProfessionalId) : IDomainEvent
{
    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
