using FluentValidation;
using MentalHealth.Application.Features.BookingAndPayments.Commands;

namespace MentalHealth.Application.Features.BookingAndPayments.Validators;

public sealed class CompleteSessionCommandValidator : AbstractValidator<CompleteSessionCommand>
{
    public CompleteSessionCommandValidator()
    {
        RuleFor(x => x.SessionId).NotEmpty();
    }
}
