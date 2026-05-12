using MediatR;

namespace MentalHealth.Application.Features.ClinicalTools.Commands;

public sealed record AddMedicationPlanCommand(
    string MedicationName,
    string Dosage,
    IReadOnlyList<TimeSpan>? ReminderLocalTimes)
    : IRequest<Guid>;
