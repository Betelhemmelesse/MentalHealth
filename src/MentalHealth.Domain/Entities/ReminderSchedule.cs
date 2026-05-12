using MentalHealth.Domain.Common;

namespace MentalHealth.Domain.Entities;

/// <summary>
/// Captures recurring reminder cues for adherence — stored as elapsed time-of-day for simplicity across time zones until Phase 2 scheduling engine lands.
/// </summary>
public sealed class ReminderSchedule : Entity
{
#pragma warning disable CS8618
    private ReminderSchedule()
    {
    }
#pragma warning restore CS8618

    private ReminderSchedule(Guid id, Guid medicationPlanId, TimeSpan timeOfDay, string tzId)
        : base(id)
    {
        MedicationPlanId = medicationPlanId;
        LocalTimeOfDay = timeOfDay;
        TargetTimeZoneId = tzId ?? "UTC";
    }

    public Guid MedicationPlanId { get; private set; }

    public TimeSpan LocalTimeOfDay { get; private set; }

    public string TargetTimeZoneId { get; private set; } = "UTC";

    internal static ReminderSchedule Create(Guid medicationPlanId, TimeSpan timeOfDay, string? timeZoneId) =>
        new(Guid.NewGuid(), medicationPlanId, timeOfDay, timeZoneId ?? "UTC");

    internal void Shift(TimeSpan localTimeOfDay, string tzId)
    {
        LocalTimeOfDay = localTimeOfDay;
        TargetTimeZoneId = string.IsNullOrWhiteSpace(tzId) ? "UTC" : tzId;
    }
}
