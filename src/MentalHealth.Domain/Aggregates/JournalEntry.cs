using MentalHealth.Domain.Common;
using MentalHealth.Domain.Enums;
using MentalHealth.Domain.Events;

namespace MentalHealth.Domain.Aggregates;

public sealed class JournalEntry : AggregateRoot
{
#pragma warning disable CS8618
    private JournalEntry()
    {
    }
#pragma warning restore CS8618

    private JournalEntry(Guid id,
        Guid patientId,
        string textContent,
        string? audioFileUrl,
        DateTimeOffset createdAtUtc,
        MoodType taggedMood,
        RiskLevel aiRiskLevel,
        string? aiSummary)
        : base(id)
    {
        PatientId = patientId;
        TextContent = textContent;
        AudioFileUrl = audioFileUrl;
        CreatedAtUtc = createdAtUtc;
        SelfTaggedMood = taggedMood;
        AiRiskLevel = aiRiskLevel;
        AiSummary = aiSummary;
    }

    public Guid PatientId { get; private set; }

    public string TextContent { get; private set; } = null!;

    public string? AudioFileUrl { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public MoodType SelfTaggedMood { get; private set; }

    public RiskLevel AiRiskLevel { get; private set; }

    public string? AiSummary { get; private set; }

    public static JournalEntry Submit(Guid patientId,
        string textContent,
        string? audioFileUrl,
        MoodType selfTaggedMood,
        RiskLevel placeholderRisk = RiskLevel.None,
        string? placeholderSummary = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(textContent);

        var entry = new JournalEntry(Guid.NewGuid(),
            patientId,
            textContent,
            audioFileUrl,
            DateTimeOffset.UtcNow,
            selfTaggedMood,
            placeholderRisk,
            placeholderSummary);

        entry.RaiseDomainEvent(new JournalSubmittedEvent(entry.Id, patientId));
        return entry;
    }

    public void ApplyAiInsight(RiskLevel riskLevel, string? summary)
    {
        AiRiskLevel = riskLevel;
        AiSummary = summary;

        if (riskLevel == RiskLevel.Severe)
            RaiseDomainEvent(new HighRiskDetectedEvent(PatientId, nameof(JournalEntry)));
    }
}
