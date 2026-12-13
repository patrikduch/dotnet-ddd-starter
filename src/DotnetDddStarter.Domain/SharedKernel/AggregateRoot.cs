namespace DotnetDddStarter.Domain.SharedKernel;

/// <summary>
/// Base class for Aggregate Roots.
///
/// An Aggregate Root is:
///  - The single entry point to a cluster of related objects (the aggregate).
///  - Responsible for invariants of that cluster.
///  - The only thing repositories load/save.
///
/// It also buffers Domain Events that are raised while business operations
/// run. The application layer dispatches them *after* the transaction commits.
/// </summary>
public abstract class AggregateRoot<TId> : Entity<TId> where TId : notnull
{
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    protected AggregateRoot(TId id) : base(id) { }

    protected void AddDomainEvent(IDomainEvent @event) => _domainEvents.Add(@event);
    public void ClearDomainEvents() => _domainEvents.Clear();
}
