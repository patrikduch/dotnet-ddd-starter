namespace DotnetDddStarter.Domain.Orders;

using DotnetDddStarter.Domain.Orders.Events;
using DotnetDddStarter.Domain.SharedKernel;
using System;
using System.Collections.Generic;


/// <summary>
/// The Order AGGREGATE ROOT.
///
/// This is where DDD really shows its value. Notice:
///
///  1. The constructor is private. An Order is created via the static
///     factory method `Create(...)` which guarantees valid initial state.
///  2. All mutating operations are NAMED AFTER the ubiquitous language
///     (AddLine, Place, Cancel) — not generic setters.
///  3. Invariants are enforced inside the aggregate. You literally CAN'T
///     place an order with zero lines or cancel a shipped one.
///  4. The lines collection is exposed as read-only. The outside world
///     mutates lines only via the root's methods.
///  5. A Domain Event (`OrderPlaced`) is raised when Place() succeeds.
///
/// This is the opposite of an "anemic model" — behaviour lives with data.
/// </summary>
public sealed class Order : AggregateRoot<OrderId>
{
    private readonly List<OrderLine> _lines = new();
    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();

    public Guid CustomerId { get; private set; }
    public Address ShippingAddress { get; private set; }
    public OrderStatus Status { get; private set; }
    public string Currency { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PlacedAtUtc { get; private set; }

    public Money Total => _lines
        .Select(l => l.LineTotal)
        .Aggregate(Money.Zero(Currency), (sum, lt) => sum.Add(lt));

    // Private ctor — use Order.Create(...) factory.
    private Order(OrderId id, Guid customerId, Address shippingAddress, string currency)
        : base(id)
    {
        CustomerId = customerId;
        ShippingAddress = shippingAddress;
        Currency = currency;
        Status = OrderStatus.Draft;
        CreatedAtUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Factory — the only way to create an Order.
    /// Guarantees the aggregate starts in a valid state.
    /// </summary>
    public static Order Create(Guid customerId, Address shippingAddress, string currency)
    {
        if (customerId == Guid.Empty) throw new ArgumentException("CustomerId required.");
        if (shippingAddress is null) throw new ArgumentNullException(nameof(shippingAddress));
        if (string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("Currency required.");

        return new Order(OrderId.New(), customerId, shippingAddress, currency);
    }

    public void AddLine(string productSku, int quantity, Money unitPrice)
    {
        EnsureMutable();

        if (unitPrice.Currency != Currency)
            throw new InvalidOperationException(
                $"Line currency ({unitPrice.Currency}) must match order currency ({Currency}).");

        // If the same product was already added, just bump the qty —
        // that invariant is easier to enforce here than anywhere else.
        var existing = _lines.FirstOrDefault(l => l.ProductSku == productSku);
        if (existing is not null)
        {
            existing.IncreaseQuantity(quantity);
            return;
        }

        _lines.Add(new OrderLine(Guid.NewGuid(), productSku, quantity, unitPrice));
    }

    /// <summary>
    /// Place the order. This is a domain-meaningful transition:
    /// Draft → Placed. Raises a Domain Event so other parts of the system
    /// can react (send email, reserve stock, ...).
    /// </summary>
    public void Place()
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException($"Cannot place an order in status {Status}.");
        if (_lines.Count == 0)
            throw new InvalidOperationException("Cannot place an order with no lines.");

        Status = OrderStatus.Placed;
        PlacedAtUtc = DateTime.UtcNow;

        AddDomainEvent(new OrderPlaced(Id, CustomerId, Total, PlacedAtUtc.Value));
    }

    public void Cancel()
    {
        if (Status is OrderStatus.Shipped or OrderStatus.Cancelled)
            throw new InvalidOperationException($"Cannot cancel an order in status {Status}.");
        Status = OrderStatus.Cancelled;
    }

    private void EnsureMutable()
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException($"Order cannot be modified in status {Status}.");
    }
}
