using MentalHealth.Domain.Common;
using MentalHealth.Domain.ValueObjects;

namespace MentalHealth.Domain.Entities;

public sealed class AvailabilitySlot : Entity
{
#pragma warning disable CS8618
    private AvailabilitySlot()
    {
    }
#pragma warning restore CS8618

    private AvailabilitySlot(Guid id, Guid professionalId, TimeRange slot, bool isBooked)
        : base(id)
    {
        ProfessionalId = professionalId;
        Slot = slot;
        IsBooked = isBooked;
    }

    public Guid ProfessionalId { get; private set; }

    public TimeRange Slot { get; private set; } = null!;

    public bool IsBooked { get; private set; }

    internal static AvailabilitySlot Create(Guid professionalId, TimeRange slot) =>
        new(Guid.NewGuid(), professionalId, slot, isBooked: false);

    public void Reserve()
    {
        if (IsBooked)
            throw new DomainException("Slot already reserved.");

        IsBooked = true;
    }

    public void Release()
    {
        if (!IsBooked)
            return;

        IsBooked = false;
    }

    internal void ReplaceSchedule(TimeRange newSlot) =>
        Slot = newSlot ?? throw new ArgumentNullException(nameof(newSlot));
}
