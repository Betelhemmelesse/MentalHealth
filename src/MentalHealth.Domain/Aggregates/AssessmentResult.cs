using MentalHealth.Domain.Common;
using MentalHealth.Domain.Enums;

namespace MentalHealth.Domain.Aggregates;

public sealed class AssessmentResult : AggregateRoot
{
#pragma warning disable CS8618
    private AssessmentResult()
    {
    }
#pragma warning restore CS8618

    private AssessmentResult(Guid id,
        Guid patientId,
        byte stressScore,
        IReadOnlyList<string>? selectedSymptoms,
        string? city)
        : base(id)
    {
        if (stressScore < 1 || stressScore > 5)
            throw new DomainException("Stress level must lie between 1 and 5.");

        PatientId = patientId;
        StressLevel = stressScore;
        SelectedSymptoms = NormalizeSymptoms(selectedSymptoms);
        City = city;

        DerivedBaselineRisk = InterpretRisk(stressScore, SelectedSymptoms);
    }

    public Guid PatientId { get; private set; }

    public byte StressLevel { get; private set; }

    public List<string> SelectedSymptoms { get; private set; } = [];

    public string? City { get; private set; }

    /// <summary>
    /// Lightweight composite signal used to personalize counselor/content recommendations ahead of richer AI onboarding.
    /// </summary>
    public string DerivedBaselineRisk { get; private set; } = string.Empty;

    public static AssessmentResult Complete(Guid patientId,
        byte stressScore,
        IReadOnlyList<string>? selectedSymptoms,
        string? city) =>
        new(Guid.NewGuid(), patientId, stressScore, selectedSymptoms, city);

    public AssessmentScoreOutcome ScoreAssessment() =>
        DerivedBaselineRisk switch
        {
            "elevated" => AssessmentScoreOutcome.CoordinateCareImmediately,
            "watch" => AssessmentScoreOutcome.MonitorClosely,
            _ => AssessmentScoreOutcome.RoutineBaseline
        };

    private static List<string> NormalizeSymptoms(IReadOnlyList<string>? symptoms)
    {
        if (symptoms is null or { Count: 0 })
            return [];

        var distinct = symptoms
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();

        return distinct;
    }

    private static string InterpretRisk(byte stressLevel, IList<string> symptoms)
    {
        if (stressLevel >= 4 && symptoms.Count >= 3)
            return "elevated";

        return stressLevel >= 3 ? "watch" : "stable";
    }
}

