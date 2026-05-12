using FluentValidation;
using MentalHealth.Application.Features.BookingAndPayments.Commands;

namespace MentalHealth.Application.Features.BookingAndPayments.Validators;

public sealed class CancelSessionCommandValidator : AbstractValidator<CancelSessionCommand>
{
    public CancelSessionCommandValidator()
    {
        RuleFor(x => x.SessionId).NotEmpty();
        RuleFor(x => x.Reason).MaximumLength(4000);
    }
}
