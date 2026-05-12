using MediatR;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Features.UsersAndProfiles.Queries;

public sealed record GetProfessionalsByTypeQuery(ProfessionalType Type) : IRequest<IReadOnlyList<ProfessionalLookupDto>>;

public sealed record ProfessionalLookupDto(
    Guid Id,
    string FullName,
    ProfessionalType Type,
    string? Bio,
    decimal HourlyRateAmount,
    string HourlyRateCurrency,
    decimal AverageRating,
    bool IsApprovedByAdmin);
