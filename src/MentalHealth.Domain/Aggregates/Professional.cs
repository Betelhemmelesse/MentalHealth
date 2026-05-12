using MentalHealth.Domain.Common;
using MentalHealth.Domain.Entities;
using MentalHealth.Domain.Enums;
using MentalHealth.Domain.ValueObjects;

namespace MentalHealth.Domain.Aggregates;

public sealed class Professional : AggregateRoot
{
#pragma warning disable CS8618
    private Professional()
    {
    }
#pragma warning restore CS8618

    private Professional(
        Guid id,
        Guid identityUserId,
        string fullName,
        ProfessionalType professionalType,
        string? bio,
        Money hourlyRate,
        bool approvedByAdmin,
        decimal averageRating)
        : base(id)
    {
        IdentityUserId = identityUserId;
        FullName = fullName;
        Type = professionalType;
        Bio = bio;
        HourlyRate = hourlyRate ?? throw new ArgumentNullException(nameof(hourlyRate));
        IsApprovedByAdmin = approvedByAdmin;
        AverageRating = Math.Clamp(averageRating, 0m, 5m);
    }

    public Guid IdentityUserId { get; private set; }

    public string FullName { get; private set; } = null!;

    public ProfessionalType Type { get; private set; }

    public string? Bio { get; private set; }

    public Money HourlyRate { get; private set; } = null!;

    public bool IsApprovedByAdmin { get; private set; }

    public decimal AverageRating { get; private set; }

    public List<AvailabilitySlot> AvailabilitySlots { get; private set; } = [];

    public List<Review> Reviews { get; private set; } = [];

    public static Professional Create(Guid identityUserId,
        string fullName,
        ProfessionalType professionalType,
        string? bio,
        Money hourlyRate) =>
        new(Guid.NewGuid(), identityUserId, fullName, professionalType, bio, hourlyRate,
            approvedByAdmin: false, averageRating: 0m);

    public void GrantAdminApproval() => IsApprovedByAdmin = true;

    public void RevokeAdminApproval() => IsApprovedByAdmin = false;

    public void UpdateProfile(string? bio) => Bio = bio;

    public void UpdateHourlyRate(Money newRate)
    {
        HourlyRate = newRate ?? throw new ArgumentNullException(nameof(newRate));
    }

    public AvailabilitySlot AddAvailability(TimeRange slot)
    {
        ArgumentNullException.ThrowIfNull(slot);
        var entry = AvailabilitySlot.Create(Id, slot);
        AvailabilitySlots.Add(entry);
        return entry;
    }

    public void RemoveAvailability(Guid slotId)
    {
        var slot = AvailabilitySlots.FirstOrDefault(s => s.Id == slotId) ??
                   throw new DomainException("Availability slot not found.");

        AvailabilitySlots.Remove(slot);
    }

    public Review AddReview(Guid patientId, int score, string? comment)
    {
        var review = Review.Create(Id, patientId, score, comment);
        Reviews.Add(review);
        AverageRating = RecalculateAverageRating();
        return review;
    }

    public void CalculateAverageRating() =>
        AverageRating = RecalculateAverageRating();

    /// <summary>
    /// Returns true when an unbooked availability window fully covers the requested session window.
    /// </summary>
    public bool CanAccommodate(TimeRange requested)
    {
        ArgumentNullException.ThrowIfNull(requested);
        return AvailabilitySlots.Any(slot => !slot.IsBooked && slot.Slot.FullyContains(requested));
    }

    private decimal RecalculateAverageRating()
    {
        if (Reviews.Count == 0)
            return 0m;

        return decimal.Round((decimal)Reviews.Average(r => r.Score), 2, MidpointRounding.AwayFromZero);
    }
}
