namespace LoanOrigination.Shared.Domain;

/// <summary>
/// Has an identity that outlives its state: a company that changed its trade name is
/// still the same company. Equality follows the identity, never the fields.
/// </summary>
public abstract class Entity<TId> : IAuditable
    where TId : notnull
{
    protected Entity(TId id) => Id = id;

    public TId Id { get; private set; }

    // Filled in by an EF Core SaveChanges interceptor, never by the domain.
    public DateTimeOffset CreatedOn { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset? LastModifiedOn { get; set; }

    public string? LastModifiedBy { get; set; }

    public override bool Equals(object? obj) =>
        obj is Entity<TId> other && GetType() == other.GetType() && Id.Equals(other.Id);

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    public static bool operator ==(Entity<TId>? left, Entity<TId>? right) => Equals(left, right);

    public static bool operator !=(Entity<TId>? left, Entity<TId>? right) => !Equals(left, right);
}
