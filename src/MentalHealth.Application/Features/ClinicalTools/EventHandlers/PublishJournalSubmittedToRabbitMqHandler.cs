using MediatR;
using MentalHealth.Application.Features.ClinicalTools.Notifications;
using MentalHealth.Application.Interfaces;

namespace MentalHealth.Application.Features.ClinicalTools.EventHandlers;

public sealed class PublishJournalSubmittedToRabbitMqHandler(IRabbitMqPublisher rabbitMqPublisher)
    : INotificationHandler<JournalSubmittedNotification>
{
    public Task Handle(JournalSubmittedNotification notification, CancellationToken cancellationToken) =>
        rabbitMqPublisher.PublishAsync(
            "mentalhealth.journal.submitted",
            new { notification.JournalEntryId, notification.PatientId },
            cancellationToken);
}
