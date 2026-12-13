namespace DotnetDddStarter.Domain.SharedKernel;

/// <summary>
/// Base class for Entities.
///
/// Key idea: an Entity is defined by its IDENTITY, not by its attributes.
/// Two Customers with the same name are still different customers.
/// Equality therefore compares Ids, never properties.
/// </summary>
public abstract class Entity<TId> : IEquatable<Entity<TId>>
    where TId : notnull
{
    public TId Id { get; protected set; }

    protected Entity(TId id)
    {
        if (EqualityComparer<TId>.Default.Equals(id, default!))
            throw new ArgumentException("Entity Id cannot be default.", nameof(id));
        Id = id;
    }

    public bool Equals(Entity<TId>? other)
        => other is not null && EqualityComparer<TId>.Default.Equals(Id, other.Id);

    public override bool Equals(object? obj) => obj is Entity<TId> e && Equals(e);
    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(Entity<TId>? a, Entity<TId>? b) => Equals(a, b);
    public static bool operator !=(Entity<TId>? a, Entity<TId>? b) => !Equals(a, b);
}

