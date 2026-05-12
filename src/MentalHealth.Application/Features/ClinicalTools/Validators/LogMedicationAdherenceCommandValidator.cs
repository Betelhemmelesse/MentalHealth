using FluentValidation;
using MentalHealth.Application.Features.ClinicalTools.Commands;

namespace MentalHealth.Application.Features.ClinicalTools.Validators;

public sealed class LogMedicationAdherenceCommandValidator : AbstractValidator<LogMedicationAdherenceCommand>
{
    public LogMedicationAdherenceCommandValidator()
    {
        RuleFor(x => x.MedicationPlanId).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
    }
}
