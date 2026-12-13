namespace DotnetDddStarter.Application.Orders;

using DotnetDddStarter.Domain.Orders;


/// <summary>
/// Application Service / Use Case handler.
///
/// Responsibilities (and LIMITS):
///  - Orchestrate: load aggregate, call domain method, save, dispatch events.
///  - Handle cross-cutting concerns (transactions, logging, auth).
///  - NO business rules here. Those belong inside the aggregate.
///
/// Notice the handler doesn't "know" how an order is placed — it just
/// tells the aggregate to place itself.
/// </summary>
public sealed class PlaceOrderHandler
{
    private readonly IOrderRepository _orders;

    public PlaceOrderHandler(IOrderRepository orders) => _orders = orders;

    public async Task<Guid> HandleAsync(PlaceOrderCommand cmd, CancellationToken ct = default)
    {
        // 1. Translate primitives at the boundary into Value Objects.
        var address = new Address(
            cmd.ShippingAddress.Street,
            cmd.ShippingAddress.City,
            cmd.ShippingAddress.Country,
            cmd.ShippingAddress.PostalCode);

        // 2. Use the factory to guarantee a valid starting state.
        var order = Order.Create(cmd.CustomerId, address, cmd.Currency);

        // 3. Let the aggregate enforce its own invariants as we build it.
        foreach (var line in cmd.Lines)
        {
            order.AddLine(
                line.ProductSku,
                line.Quantity,
                new Money(line.UnitPrice, cmd.Currency));
        }

        // 4. Domain-meaningful transition — raises OrderPlaced event.
        order.Place();

        // 5. Persist through the repository abstraction.
        await _orders.AddAsync(order, ct);
        await _orders.SaveChangesAsync(ct);

        // (In a real app: dispatch order.DomainEvents to handlers here,
        //  AFTER SaveChanges, then ClearDomainEvents().)

        return order.Id.Value;
    }
}

