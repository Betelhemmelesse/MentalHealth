using FluentValidation;
using MentalHealth.Application.Features.BookingAndPayments.Commands;

namespace MentalHealth.Application.Features.BookingAndPayments.Validators;

public sealed class ConfirmSessionCommandValidator : AbstractValidator<ConfirmSessionCommand>
{
    public ConfirmSessionCommandValidator()
    {
        RuleFor(x => x.SessionId).NotEmpty();
    }
}
