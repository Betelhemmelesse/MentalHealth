using FluentValidation;
using MentalHealth.Application.Features.ContentAndAffirmations.Commands;

namespace MentalHealth.Application.Features.ContentAndAffirmations.Validators;

public sealed class AddContentItemCommandValidator : AbstractValidator<AddContentItemCommand>
{
    public AddContentItemCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.MediaUrl).NotEmpty().MaximumLength(2048);
    }
}
