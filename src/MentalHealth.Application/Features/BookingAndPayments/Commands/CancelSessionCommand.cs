using MediatR;

namespace MentalHealth.Application.Features.BookingAndPayments.Commands;

public sealed record CancelSessionCommand(Guid SessionId, string? Reason) : IRequest;
