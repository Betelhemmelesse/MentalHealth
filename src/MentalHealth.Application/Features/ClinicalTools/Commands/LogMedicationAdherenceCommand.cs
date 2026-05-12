using MediatR;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Application.Features.ClinicalTools.Commands;

public sealed record LogMedicationAdherenceCommand(
    Guid MedicationPlanId,
    DateOnly Day,
    AdherenceStatus Status)
    : IRequest<Guid>;
