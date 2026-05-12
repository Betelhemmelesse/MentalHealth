using FluentValidation;
using MentalHealth.Application.Features.Community.Commands;

namespace MentalHealth.Application.Features.Community.Validators;

public sealed class AddPositivityChainMessageCommandValidator : AbstractValidator<AddPositivityChainMessageCommand>
{
    public AddPositivityChainMessageCommandValidator()
    {
        RuleFor(x => x.Message).NotEmpty().MaximumLength(2000);
    }
}
