namespace DotnetDddStarter.Domain.SharedKernel;

/// <summary>
/// Marker interface for Domain Events.
///
/// Domain Events express "something business-meaningful happened in the past".
/// They are immutable, named in past tense (OrderPlaced, PaymentReceived),
/// and are how aggregates tell the rest of the system about their changes
/// without being coupled to it.
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}