using FluentValidation;
using MentalHealth.Application.Features.Auth.Commands;

namespace MentalHealth.Application.Features.Auth.Validators;

public sealed class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
{
    private static readonly string[] AllowedRoles = ["Admin", "Patient", "Professional"];

    public RegisterUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Role).Must(r => AllowedRoles.Contains(r, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Role must be one of: Admin, Patient, Professional.");
        RuleFor(x => x.WalletCurrency).NotEmpty().MaximumLength(16);

        When(x => string.Equals(x.Role, "Professional", StringComparison.OrdinalIgnoreCase), () =>
        {
            RuleFor(x => x.ProfessionalType).NotNull();
            RuleFor(x => x.ProfessionalHourlyRate).NotNull().GreaterThan(0);
            RuleFor(x => x.ProfessionalHourlyRateCurrency).NotEmpty().MaximumLength(16)
                .When(x => x.ProfessionalHourlyRate.HasValue);
        });
    }
}
