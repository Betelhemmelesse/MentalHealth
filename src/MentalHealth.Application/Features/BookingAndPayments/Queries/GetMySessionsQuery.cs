using MediatR;

namespace MentalHealth.Application.Features.BookingAndPayments.Queries;

public sealed record GetMySessionsQuery : IRequest<IReadOnlyList<SessionListItemDto>>;

public sealed record SessionListItemDto(
    Guid Id,
    Guid ProfessionalId,
    string ProfessionalName,
    DateTimeOffset ScheduleStart,
    DateTimeOffset ScheduleEnd,
    string Status);
