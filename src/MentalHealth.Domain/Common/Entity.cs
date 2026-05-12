namespace MentalHealth.Domain.Common;

/// <summary>
/// Convenience alias for <see cref="EntityBase{TId}"/> with <see cref="Guid"/> keys.
/// </summary>
public abstract class Entity : EntityBase<Guid>
{
#pragma warning disable CS8618
    protected Entity()
    {
    }
#pragma warning restore CS8618

    protected Entity(Guid id) : base(id)
    {
    }
}
