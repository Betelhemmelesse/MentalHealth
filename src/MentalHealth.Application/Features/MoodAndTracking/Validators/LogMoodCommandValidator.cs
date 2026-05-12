using FluentValidation;
using MentalHealth.Application.Features.MoodAndTracking.Commands;

namespace MentalHealth.Application.Features.MoodAndTracking.Validators;

public sealed class LogMoodCommandValidator : AbstractValidator<LogMoodCommand>
{
    public LogMoodCommandValidator()
    {
        RuleFor(x => x.Mood).IsInEnum();
    }
}
