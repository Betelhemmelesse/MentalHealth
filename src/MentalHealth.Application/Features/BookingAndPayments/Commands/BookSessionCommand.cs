using MediatR;

namespace MentalHealth.Application.Features.BookingAndPayments.Commands;

public sealed record BookSessionCommand(Guid ProfessionalId, DateTimeOffset Start, DateTimeOffset End)
    : IRequest<Guid>;
