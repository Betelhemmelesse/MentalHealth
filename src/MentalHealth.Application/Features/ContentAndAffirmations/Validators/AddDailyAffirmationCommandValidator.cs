using FluentValidation;
using MentalHealth.Application.Features.ContentAndAffirmations.Commands;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Validators;

public sealed class AddDailyAffirmationCommandValidator : AbstractValidator<AddDailyAffirmationCommand>
{
    public AddDailyAffirmationCommandValidator()
    {
        RuleFor(x => x.TextContent).NotEmpty().MaximumLength(2000);
        RuleFor(x => x.TargetMood).IsInEnum();
    }
}
