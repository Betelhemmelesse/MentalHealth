using MediatR;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Features.Auth.Commands;

public sealed record RegisterUserCommand(
    string Email,
    string Password,
    string FullName,
    string Role,
    string WalletCurrency = "USD",
    ProfessionalType? ProfessionalType = null,
    decimal? ProfessionalHourlyRate = null,
    string? ProfessionalHourlyRateCurrency = null)
    : IRequest<AuthTokenResponse>;

public sealed record AuthTokenResponse(Guid UserId, string AccessToken, IReadOnlyList<string> Roles);
