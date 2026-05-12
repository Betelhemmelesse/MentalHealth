using MentalHealth.Domain.Common;

namespace MentalHealth.Domain.Entities;

public sealed class TrackedSymptom : Entity
{
#pragma warning disable CS8618
    private TrackedSymptom()
    {
    }
#pragma warning restore CS8618

    private TrackedSymptom(Guid id, Guid moodLogId, string symptomName, int severityScore)
        : base(id)
    {
        if (severityScore < 1 || severityScore > 10)
            throw new DomainException("Severity scores must remain between 1 and 10.");

        MoodLogId = moodLogId;
        SymptomName = symptomName;
        SeverityScore = severityScore;
    }

    public Guid MoodLogId { get; private set; }

    public string SymptomName { get; private set; } = null!;

    /// <summary>
    /// Lightweight clinical intensity signal (Phase 2 can refine via AI correlations).
    /// </summary>
    public int SeverityScore { get; private set; }

    internal static TrackedSymptom Create(Guid moodLogId, string symptomName, int severityScore)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(symptomName);
        return new TrackedSymptom(Guid.NewGuid(), moodLogId, symptomName, severityScore);
    }
}
