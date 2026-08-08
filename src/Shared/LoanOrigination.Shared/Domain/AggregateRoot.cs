namespace LoanOrigination.Shared.Domain;

/// <summary>
/// The one entity in a cluster the outside world is allowed to reach for. Its cluster
/// is loaded, changed and saved through it, which makes it the unit a transaction
/// wraps around. It also records what happened to it; who dispatches those events is
/// decided in 1.11.
/// </summary>
public abstract class AggregateRoot<TId> : Entity<TId>
    where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = [];

    protected AggregateRoot(TId id) : base(id)
    {
    }

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public void ClearDomainEvents() => _domainEvents.Clear();

    protected void Raise(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);
}
