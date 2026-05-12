using FluentValidation;
using MentalHealth.Application.Features.Community.Commands;

namespace MentalHealth.Application.Features.Community.Validators;

public sealed class CreateCommunityGroupPostCommandValidator : AbstractValidator<CreateCommunityGroupPostCommand>
{
    public CreateCommunityGroupPostCommandValidator()
    {
        RuleFor(x => x.CommunityGroupId).NotEmpty();
        RuleFor(x => x.Content).NotEmpty().MaximumLength(4000);
    }
}
