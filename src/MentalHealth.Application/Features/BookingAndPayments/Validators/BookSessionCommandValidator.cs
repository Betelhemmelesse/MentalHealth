using FluentValidation;
using MentalHealth.Application.Features.BookingAndPayments.Commands;

namespace MentalHealth.Application.Features.BookingAndPayments.Validators;

public sealed class BookSessionCommandValidator : AbstractValidator<BookSessionCommand>
{
    public BookSessionCommandValidator()
    {
        RuleFor(x => x.ProfessionalId).NotEmpty();
        RuleFor(x => x.End).GreaterThan(x => x.Start);
    }
}
