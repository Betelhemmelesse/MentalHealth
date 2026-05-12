using FluentValidation;
using MentalHealth.Application.Features.ClinicalTools.Commands;

namespace MentalHealth.Application.Features.ClinicalTools.Validators;

public sealed class AddMedicationPlanCommandValidator : AbstractValidator<AddMedicationPlanCommand>
{
    public AddMedicationPlanCommandValidator()
    {
        RuleFor(x => x.MedicationName).NotEmpty().MaximumLength(250);
        RuleFor(x => x.Dosage).NotEmpty().MaximumLength(200);
        RuleForEach(x => x.ReminderLocalTimes)
            .Must(t => t >= TimeSpan.Zero && t < TimeSpan.FromDays(1))
            .When(x => x.ReminderLocalTimes is { Count: > 0 })
            .WithMessage("Reminder must be a time-of-day between 00:00:00 and 23:59:59.");
    }
}
