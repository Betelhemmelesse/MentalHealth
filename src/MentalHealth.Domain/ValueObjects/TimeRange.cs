using MentalHealth.Domain.Common;

namespace MentalHealth.Domain.ValueObjects;

/// <summary>
/// Inclusive-exclusive scheduling window: [Start, End) semantics are avoided; both ends are inclusive instants with invariant End &gt; Start.
/// </summary>
public sealed class TimeRange : IEquatable<TimeRange>
{
#pragma warning disable CS8618
    private TimeRange()
    {
    }
#pragma warning restore CS8618

    private TimeRange(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start)
            throw new DomainException("TimeRange end must be after start.");

        Start = start;
        End = end;
    }

    public DateTimeOffset Start { get; private set; }

    public DateTimeOffset End { get; private set; }

    public static TimeRange Create(DateTimeOffset start, DateTimeOffset end) =>
        new(start, end);

    public TimeSpan Duration =>
        End - Start;

    /// <summary>
    /// True when this range fully covers <paramref name="other"/> (same or wider window).
    /// </summary>
    public bool FullyContains(TimeRange other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Start <= other.Start && End >= other.End;
    }

    /// <summary>
    /// True when the two ranges overlap (share any instant strictly between boundaries).
    /// </summary>
    public bool Overlaps(TimeRange other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Start < other.End && other.Start < End;
    }

    /// <summary>
    /// Billable decimal hours derived from duration (minimum one minute of billable time).
    /// </summary>
    public decimal BillableHours
    {
        get
        {
            var minutes = Math.Max(Duration.TotalMinutes, 1d);
            return decimal.Round((decimal)(minutes / 60d), 4, MidpointRounding.AwayFromZero);
        }
    }

    public bool Equals(TimeRange? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return Start.Equals(other.Start) && End.Equals(other.End);
    }

    public override bool Equals(object? obj) =>
        Equals(obj as TimeRange);

    public override int GetHashCode() =>
        HashCode.Combine(Start, End);

    public static bool operator ==(TimeRange? left, TimeRange? right) =>
        Equals(left, right);

    public static bool operator !=(TimeRange? left, TimeRange? right) =>
        !Equals(left, right);
}
