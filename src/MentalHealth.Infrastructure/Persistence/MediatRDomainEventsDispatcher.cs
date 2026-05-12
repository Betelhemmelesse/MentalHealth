using MediatR;
using MentalHealth.Application.Features.BookingAndPayments.Notifications;
using MentalHealth.Application.Features.ClinicalTools.Notifications;
using MentalHealth.Application.Interfaces;
using MentalHealth.Domain.Events;
using MentalHealth.Domain.Interfaces;

namespace MentalHealth.Infrastructure.Persistence;

/// <summary>
/// Translates primitives raised by aggregates into MediatR <see cref="INotification"/> messages without leaking transport concerns into Domain.
/// </summary>
public sealed class MediatRDomainEventsDispatcher(IPublisher publisher) : IDomainEventsDispatcher
{
    private readonly IPublisher _publisher = publisher;

    public async Task DispatchAsync(IReadOnlyCollection<IDomainEvent> events,
        CancellationToken cancellationToken = default)
    {
        foreach (var evt in events)
        {
            switch (evt)
            {
                case SessionCompletedEvent sce:
                    await _publisher.Publish(new SessionCompletedNotification(sce.SessionId), cancellationToken);
                    break;
                case AppointmentBookedEvent booked:
                    await _publisher.Publish(
                        new AppointmentBookedNotification(booked.SessionId, booked.PatientId, booked.ProfessionalId),
                        cancellationToken);
                    break;
                case JournalSubmittedEvent submitted:
                    await _publisher.Publish(
                        new JournalSubmittedNotification(submitted.JournalEntryId, submitted.PatientId),
                        cancellationToken);
                    break;
            }
        }
    }
}
