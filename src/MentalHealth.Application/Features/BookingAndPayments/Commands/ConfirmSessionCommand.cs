using MediatR;

namespace MentalHealth.Application.Features.BookingAndPayments.Commands;

public sealed record ConfirmSessionCommand(Guid SessionId) : IRequest;
