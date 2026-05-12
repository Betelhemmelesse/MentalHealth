using MentalHealth.Domain.Common;

namespace MentalHealth.Domain.Entities;

public sealed class TrustedContact : Entity
{
#pragma warning disable CS8618
    private TrustedContact()
    {
    }
#pragma warning restore CS8618

    private TrustedContact(Guid id, Guid patientId, string name, string phoneNumber)
        : base(id)
    {
        PatientId = patientId;
        Name = name;
        PhoneNumber = phoneNumber;
    }

    public Guid PatientId { get; private set; }

    public string Name { get; private set; } = null!;

    public string PhoneNumber { get; private set; } = null!;

    internal static TrustedContact Create(Guid patientId, string name, string phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(phoneNumber);

        return new TrustedContact(Guid.NewGuid(), patientId, name, phoneNumber);
    }
}
