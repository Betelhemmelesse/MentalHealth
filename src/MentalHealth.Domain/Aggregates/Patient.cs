using MentalHealth.Domain.Common;
using MentalHealth.Domain.Entities;
using MentalHealth.Domain.ValueObjects;

namespace MentalHealth.Domain.Aggregates;

public sealed class Patient : AggregateRoot
{
#pragma warning disable CS8618
    private Patient()
    {
    }
#pragma warning restore CS8618

    private Patient(
        Guid id,
        Guid identityUserId,
        string fullName,
        Money walletBalance,
        UserPreferences preferences)
        : base(id)
    {
        IdentityUserId = identityUserId;
        FullName = fullName;
        WalletBalance = walletBalance ?? throw new ArgumentNullException(nameof(walletBalance));
        Preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
    }

    public Guid IdentityUserId { get; private set; }

    public string FullName { get; private set; } = null!;

    public Money WalletBalance { get; private set; } = null!;

    public UserPreferences Preferences { get; private set; } = null!;

    /// <remarks>Collection materialization targeted for EF Core relationship mapping.</remarks>
    public List<TrustedContact> TrustedContacts { get; private set; } = [];

    public static Patient Register(Guid identityUserId, string fullName, Money openingBalance,
        UserPreferences preferences)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
        return new Patient(Guid.NewGuid(), identityUserId, fullName, openingBalance, preferences);
    }

    public TrustedContact AddTrustedContact(string displayName, string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(displayName);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

        var trusted = TrustedContact.Create(Id, displayName, phoneNumber);
        TrustedContacts.Add(trusted);
        return trusted;
    }

    public void UpdatePreferences(UserPreferences preferences)
    {
        Preferences = preferences ?? throw new ArgumentNullException(nameof(preferences));
    }

    public void FundWallet(Money credit)
    {
        ArgumentNullException.ThrowIfNull(credit);

        WalletBalance = Money.Add(WalletBalance, credit);
    }

    public void ChargeWallet(Money debit)
    {
        ArgumentNullException.ThrowIfNull(debit);

        WalletBalance.EnsureSameCurrencyAs(debit);

        var next = WalletBalance.Amount - debit.Amount;

        if (next < 0)
            throw new DomainException("Patient wallet lacks sufficient funds for this debit.");

        WalletBalance = Money.Create(next, WalletBalance.Currency);
    }
}
