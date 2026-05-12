using MediatR;

namespace MentalHealth.Application.Features.BookingAndPayments.Queries;

public sealed record GetProfessionalEarningsQuery : IRequest<ProfessionalEarningsDto>;

public sealed record ProfessionalEarningsDto(
    decimal TotalProfessionalEarnings,
    string Currency,
    int PaymentCount);
