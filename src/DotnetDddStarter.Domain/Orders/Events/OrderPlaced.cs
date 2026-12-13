namespace DotnetDddStarter.Domain.Orders.Events;

using DotnetDddStarter.Domain.SharedKernel;

/// <summary>
/// Domain Event — immutable, past-tense, tells the rest of the system
/// that a business-meaningful change happened inside the Order aggregate.
/// </summary>
public sealed record OrderPlaced(
    OrderId OrderId,
    Guid CustomerId,
    Money Total,
    DateTime OccurredOnUtc) : IDomainEvent;
