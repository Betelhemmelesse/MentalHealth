using FluentValidation;
using MentalHealth.Application.Features.Assessments.Commands;

namespace MentalHealth.Application.Features.Assessments.Validators;

public sealed class SubmitAssessmentCommandValidator : AbstractValidator<SubmitAssessmentCommand>
{
    public SubmitAssessmentCommandValidator()
    {
        RuleFor(x => x.StressScore).InclusiveBetween((byte)1, (byte)5);
        RuleFor(x => x.SelectedSymptoms).NotNull();
        RuleForEach(x => x.SelectedSymptoms).NotEmpty().MaximumLength(200);
        RuleFor(x => x.City).MaximumLength(200);
    }
}
