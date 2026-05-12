using MentalHealth.Domain.Common;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Domain.Aggregates;

public sealed class DailyAffirmation : AggregateRoot
{
#pragma warning disable CS8618
    private DailyAffirmation()
    {
    }
#pragma warning restore CS8618

    private DailyAffirmation(Guid id, string copy, MoodType targetMood, bool isActive)
        : base(id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(copy);
        TextContent = copy;
        TargetMood = targetMood;
        IsActive = isActive;
    }

    public string TextContent { get; private set; } = null!;

    public MoodType TargetMood { get; private set; }

    public bool IsActive { get; private set; }

    public static DailyAffirmation Compose(string textContent,
        MoodType targetMood) =>
        new(Guid.NewGuid(), textContent, targetMood, isActive: true);

    public void UpdateCopy(string refreshedCopy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(refreshedCopy);
        TextContent = refreshedCopy;
    }

    public void PivotMood(MoodType mood) => TargetMood = mood;

    public void Pause() => IsActive = false;

    public void Activate() => IsActive = true;
}
