using MentalHealth.Domain.Common;
using MentalHealth.Domain.Entities;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Domain.Aggregates;

public sealed class MedicationPlan : AggregateRoot
{
#pragma warning disable CS8618
    private MedicationPlan()
    {
    }
#pragma warning restore CS8618

    private MedicationPlan(Guid id, Guid patientId, string medicationName, string dosage)
        : base(id)
    {
        PatientId = patientId;
        MedicationName = medicationName;
        Dosage = dosage;
    }

    public Guid PatientId { get; private set; }

    public string MedicationName { get; private set; } = null!;

    public string Dosage { get; private set; } = null!;

    public List<ReminderSchedule> ReminderSchedules { get; private set; } = [];

    public List<AdherenceLog> AdherenceLogs { get; private set; } = [];

    public static MedicationPlan Draft(Guid patientId, string medicationName, string dosage)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(medicationName);
        ArgumentException.ThrowIfNullOrWhiteSpace(dosage);
        return new MedicationPlan(Guid.NewGuid(), patientId, medicationName, dosage);
    }

    public ReminderSchedule AddReminder(TimeSpan localTimeOfDay, string? timeZoneId = null)
    {
        var schedule = ReminderSchedule.Create(Id, localTimeOfDay, timeZoneId);
        ReminderSchedules.Add(schedule);
        return schedule;
    }

    public void ShiftReminder(Guid scheduleId, TimeSpan localTimeOfDay, string? timeZoneId)
    {
        var schedule =
            ReminderSchedules.FirstOrDefault(s => s.Id == scheduleId) ??
            throw new DomainException("Reminder schedule not located.");

        schedule.Shift(localTimeOfDay, timeZoneId ?? "UTC");
    }

    public AdherenceLog LogAdherence(DateOnly day, AdherenceStatus status)
    {
        var entry = AdherenceLog.Create(Id, day, status);
        AdherenceLogs.Add(entry);
        return entry;
    }
}
