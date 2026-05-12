using MentalHealth.Domain.Common;

namespace MentalHealth.Domain.ValueObjects;

/// <summary>
/// Immutable-by-convention money value (EF Core rehydrates via private setters).
/// </summary>
public sealed class Money : IEquatable<Money>
{
    private const int Scale = 2;

#pragma warning disable CS8618
    private Money()
    {
    }
#pragma warning restore CS8618

    private Money(decimal amount, string currency)
    {
        if (amount < 0)
            throw new DomainException("Money amount cannot be negative.");

        if (string.IsNullOrWhiteSpace(currency))
            throw new DomainException("Currency must be provided.");

        Amount = decimal.Round(amount, Scale, MidpointRounding.AwayFromZero);
        Currency = currency.Trim().ToUpperInvariant();
    }

    public decimal Amount { get; private set; }

    public string Currency { get; private set; } = null!;

    public static Money Create(decimal amount, string currency) =>
        new(amount, currency);

    public static Money Zero(string currency) =>
        Create(0, currency);

    public static Money Add(Money left, Money right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        left.EnsureSameCurrencyAs(right);
        return Create(left.Amount + right.Amount, left.Currency);
    }

    public static Money Subtract(Money left, Money right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        left.EnsureSameCurrencyAs(right);
        var next = left.Amount - right.Amount;
        if (next < 0)
            throw new DomainException("Subtraction would produce a negative amount.");
        return Create(next, left.Currency);
    }

    public Money Multiply(decimal multiplier)
    {
        if (multiplier < 0)
            throw new DomainException("Multiplier cannot be negative.");
        return Create(Amount * multiplier, Currency);
    }

    public void EnsureSameCurrencyAs(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (!Currency.Equals(other.Currency, StringComparison.OrdinalIgnoreCase))
            throw new DomainException("Money operations require matching currency codes.");
    }

    public bool Equals(Money? other)
    {
        if (ReferenceEquals(null, other)) return false;
        if (ReferenceEquals(this, other)) return true;
        return Amount == other.Amount && Currency.Equals(other.Currency, StringComparison.OrdinalIgnoreCase);
    }

    public override bool Equals(object? obj) =>
        Equals(obj as Money);

    public override int GetHashCode() =>
        HashCode.Combine(Amount, Currency);

    public static bool operator ==(Money? left, Money? right) =>
        Equals(left, right);

    public static bool operator !=(Money? left, Money? right) =>
        !Equals(left, right);

    public override string ToString() =>
        $"{Amount:0.00} {Currency}";
}
