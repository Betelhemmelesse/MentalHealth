using MediatR;

namespace MentalHealth.Application.Features.BookingAndPayments.Commands;

public sealed record CompleteSessionCommand(Guid SessionId) : IRequest<CompleteSessionResult>;

public sealed record CompleteSessionResult(Guid PaymentId);
