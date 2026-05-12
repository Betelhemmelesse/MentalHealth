using MentalHealth.Domain.Common;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Domain.Entities;

public sealed class AdherenceLog : Entity
{
#pragma warning disable CS8618
    private AdherenceLog()
    {
    }
#pragma warning restore CS8618

    private AdherenceLog(Guid id, Guid medicationPlanId, DateOnly day, AdherenceStatus status)
        : base(id)
    {
        MedicationPlanId = medicationPlanId;
        Day = day;
        Status = status;
    }

    public Guid MedicationPlanId { get; private set; }

    public DateOnly Day { get; private set; }

    public AdherenceStatus Status { get; private set; }

    internal static AdherenceLog Create(Guid medicationPlanId, DateOnly day, AdherenceStatus status) =>
        new(Guid.NewGuid(), medicationPlanId, day, status);

    internal void UpdateStatus(AdherenceStatus status) => Status = status;
}
