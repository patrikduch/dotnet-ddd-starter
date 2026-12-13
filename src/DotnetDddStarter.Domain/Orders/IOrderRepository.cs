namespace DotnetDddStarter.Domain.Orders;


/// <summary>
/// Repository CONTRACT for the Order aggregate.
///
/// Rules of thumb for DDD repositories:
///  - One repository per aggregate root (never per entity inside one).
///  - Interface lives in the Domain layer; implementation in Infrastructure.
///  - Methods speak the ubiquitous language, not SQL.
///  - Don't expose IQueryable here — that leaks persistence into the domain.
///    For complex queries/reports, use a separate Read Model / Query Service.
/// </summary>
public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(OrderId id, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
    Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}

