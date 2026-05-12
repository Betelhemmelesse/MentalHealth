using MentalHealth.Domain.Common;
using MentalHealth.Domain.ValueObjects;

namespace MentalHealth.Domain.Aggregates;

/// <summary>
/// Ledger entry for a completed session. The 80/20 split is enforced only inside this aggregate's constructor/factory path.
/// </summary>
public sealed class Payment : AggregateRoot
{
    private const decimal PlatformShare = 0.20m;

    private Payment()
    {
    }

    /// <summary>
    /// Platform fee is exactly 20% of <paramref name="totalAmount"/> (rounded); professional earnings are the residual so totals always reconcile.
    /// </summary>
    private Payment(Guid id,
        Guid sessionId,
        Guid patientId,
        Guid professionalId,
        Money totalAmount,
        DateTimeOffset processedAtUtc)
        : base(id)
    {
        ArgumentNullException.ThrowIfNull(totalAmount);

        var currency = totalAmount.Currency;
        var totalRounded = decimal.Round(totalAmount.Amount, 2, MidpointRounding.AwayFromZero);

        var platformAmount = decimal.Round(totalRounded * PlatformShare, 2, MidpointRounding.AwayFromZero);
        var professionalAmount = decimal.Round(totalRounded - platformAmount, 2, MidpointRounding.AwayFromZero);

        if (platformAmount < 0 || professionalAmount < 0)
            throw new DomainException("Payment split produced negative components.");

        var recomposed = decimal.Round(platformAmount + professionalAmount, 2, MidpointRounding.AwayFromZero);
        if (recomposed != totalRounded)
            throw new DomainException("Payment components must sum to the total amount.");

        SessionId = sessionId;
        PatientId = patientId;
        ProfessionalId = professionalId;
        TotalAmount = Money.Create(totalRounded, currency);
        PlatformFee = Money.Create(platformAmount, currency);
        ProfessionalEarnings = Money.Create(professionalAmount, currency);
        ProcessedAtUtc = processedAtUtc;
    }

    public Guid SessionId { get; private set; }

    public Guid PatientId { get; private set; }

    public Guid ProfessionalId { get; private set; }

    public Money TotalAmount { get; private set; } = null!;

    public Money PlatformFee { get; private set; } = null!;

    public Money ProfessionalEarnings { get; private set; } = null!;

    public DateTimeOffset ProcessedAtUtc { get; private set; }

    public static Payment CreateForCompletedSession(
        Guid sessionId,
        Guid patientId,
        Guid professionalId,
        Money totalAmount,
        DateTimeOffset? processedAtUtc = null) =>
        new(
            Guid.NewGuid(),
            sessionId,
            patientId,
            professionalId,
            totalAmount,
            processedAtUtc ?? DateTimeOffset.UtcNow);
}
