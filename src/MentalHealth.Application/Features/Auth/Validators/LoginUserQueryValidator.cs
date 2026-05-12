using FluentValidation;
using MentalHealth.Application.Features.Auth.Queries;

namespace MentalHealth.Application.Features.Auth.Validators;

public sealed class LoginUserQueryValidator : AbstractValidator<LoginUserQuery>
{
    public LoginUserQueryValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}
