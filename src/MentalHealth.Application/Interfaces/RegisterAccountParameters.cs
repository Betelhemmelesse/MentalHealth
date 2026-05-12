using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Interfaces;

public sealed record RegisterAccountParameters(
    string Email,
    string Password,
    string FullName,
    string Role,
    string WalletCurrency,
    ProfessionalType? ProfessionalType,
    decimal? ProfessionalHourlyRate,
    string? ProfessionalHourlyRateCurrency);
