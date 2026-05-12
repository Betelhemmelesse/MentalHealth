using FluentValidation;
using MentalHealth.Application.Features.ClinicalTools.Commands;

namespace MentalHealth.Application.Features.ClinicalTools.Validators;

public sealed class CreateJournalEntryCommandValidator : AbstractValidator<CreateJournalEntryCommand>
{
    public CreateJournalEntryCommandValidator()
    {
        RuleFor(x => x.TextContent).NotEmpty().MaximumLength(8000);
        RuleFor(x => x.AudioFileUrl).MaximumLength(2048);
        RuleFor(x => x.SelfTaggedMood).IsInEnum();
    }
}
