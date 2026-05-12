using FluentValidation;
using MentalHealth.Application.Features.Patients.Commands;

namespace MentalHealth.Application.Features.Patients.Validators;

public sealed class FundWalletCommandValidator : AbstractValidator<FundWalletCommand>
{
    public FundWalletCommandValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.Currency).NotEmpty().MaximumLength(16);
    }
}
