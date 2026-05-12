using MediatR;

namespace MentalHealth.Application.Features.BookingAndPayments.Notifications;

public sealed record SessionCompletedNotification(Guid SessionId) : INotification;
