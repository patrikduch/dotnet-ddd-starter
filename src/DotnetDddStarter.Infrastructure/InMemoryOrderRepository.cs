namespace DotnetDddStarter.Infrastructure;

using DotnetDddStarter.Domain.Orders;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

/// <summary>
/// In-memory Repository implementation.
///
/// This lives in the Infrastructure layer because it's a technical detail.
/// If you swap this for EF Core / Dapper / Cosmos later, the Domain and
/// Application layers don't change at all — that's the whole point of
/// the dependency-inversion arrow pointing inward.
/// </summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _store = new();

    public Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct = default)
        => Task.FromResult(_store.TryGetValue(id.Value, out var o) ? o : null);

    public Task AddAsync(Order order, CancellationToken ct = default)
    {
        _store[order.Id.Value] = order;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct = default)
        => Task.FromResult((IReadOnlyList<Order>)_store.Values.ToList());

    // No-op for in-memory; represents a Unit-of-Work commit in a real impl.
    public Task SaveChangesAsync(CancellationToken ct = default) => Task.CompletedTask;
}

