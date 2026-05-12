namespace MentalHealth.Domain.Common;

/// <summary>
/// Base type for all entities with identity (aligned with mature DDD / shared-kernel style layouts).
/// </summary>
public abstract class EntityBase<TId>
    where TId : IEquatable<TId>
{
    public TId Id { get; protected set; } = default!;

#pragma warning disable CS8618
    protected EntityBase()
    {
        // EF Core materialization
    }
#pragma warning restore CS8618

    protected EntityBase(TId id) => Id = id;

    public override bool Equals(object? obj)
    {
        if (obj is not EntityBase<TId> other || other.GetType() != GetType())
            return false;

        if (Id.Equals(default!))
            return ReferenceEquals(this, other);

        return Id.Equals(other.Id);
    }

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    public static bool operator ==(EntityBase<TId>? left, EntityBase<TId>? right) => Equals(left, right);

    public static bool operator !=(EntityBase<TId>? left, EntityBase<TId>? right) => !Equals(left, right);
}
