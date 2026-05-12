using MediatR;

namespace MentalHealth.Application.Features.ClinicalTools.Notifications;

public sealed record JournalSubmittedNotification(Guid JournalEntryId, Guid PatientId) : INotification;
