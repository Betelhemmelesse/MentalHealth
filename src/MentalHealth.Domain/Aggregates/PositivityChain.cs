using MentalHealth.Domain.Common;

namespace MentalHealth.Domain.Aggregates;

public sealed class PositivityChain : AggregateRoot
{
#pragma warning disable CS8618
    private PositivityChain()
    {
    }
#pragma warning restore CS8618

    private PositivityChain(Guid id, Guid creatorPatientId, string message, DateTimeOffset createdAtUtc)
        : base(id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        CreatorPatientId = creatorPatientId;
        Message = message;
        CreatedAtUtc = createdAtUtc;
    }

    public Guid CreatorPatientId { get; private set; }

    public string Message { get; private set; } = null!;

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public static PositivityChain Link(Guid creatorPatientId, string message) =>
        new(Guid.NewGuid(), creatorPatientId, message, DateTimeOffset.UtcNow);
}
