using MentalHealth.Domain.Common;
using MentalHealth.Domain.Entities;
using MentalHealth.Domain.Enums;
using MentalHealth.Domain.Events;

namespace MentalHealth.Domain.Aggregates;

public sealed class MoodLog : AggregateRoot
{
#pragma warning disable CS8618
    private MoodLog()
    {
    }
#pragma warning restore CS8618

    private MoodLog(Guid id,
        Guid patientId,
        MoodType moodType,
        DateTimeOffset loggedAtUtc)
        : base(id)
    {
        PatientId = patientId;
        MoodType = moodType;
        LoggedAtUtc = loggedAtUtc;
    }

    public Guid PatientId { get; private set; }

    public MoodType MoodType { get; private set; }

    public DateTimeOffset LoggedAtUtc { get; private set; }

    public List<TrackedSymptom> TrackedSymptoms { get; private set; } = [];

    public static MoodLog Capture(Guid patientId,
        MoodType moodType,
        DateTimeOffset loggedAtUtc)
    {
        var log = new MoodLog(Guid.NewGuid(), patientId, moodType, loggedAtUtc);
        log.RaiseDomainEvent(new MoodLoggedEvent(log.Id, patientId));
        return log;
    }

    public TrackedSymptom TrackSymptom(string symptomName, int severityScore)
    {
        var symptom = TrackedSymptom.Create(Id, symptomName, severityScore);
        TrackedSymptoms.Add(symptom);
        return symptom;
    }
}
