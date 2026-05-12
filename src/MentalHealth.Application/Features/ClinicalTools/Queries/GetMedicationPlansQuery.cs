using MediatR;

namespace MentalHealth.Application.Features.ClinicalTools.Queries;

public sealed record GetMedicationPlansQuery : IRequest<IReadOnlyList<MedicationPlanItemDto>>;

public sealed record MedicationPlanItemDto(
    Guid Id,
    string MedicationName,
    string Dosage,
    IReadOnlyList<MedicationReminderDto> Reminders);

public sealed record MedicationReminderDto(
    Guid Id,
    TimeSpan LocalTimeOfDay,
    string TargetTimeZoneId);
