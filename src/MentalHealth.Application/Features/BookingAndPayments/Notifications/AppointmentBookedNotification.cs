using MediatR;

namespace MentalHealth.Application.Features.BookingAndPayments.Notifications;

public sealed record AppointmentBookedNotification(Guid SessionId, Guid PatientId, Guid ProfessionalId)
    : INotification;
