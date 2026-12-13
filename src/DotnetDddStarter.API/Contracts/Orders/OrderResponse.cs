namespace DotnetDddStarter.API.Contracts.Orders;

public sealed record OrderResponse(
    Guid Id,
    Guid CustomerId,
    string Status,
    string Currency,
    decimal Total,
    DateTime? PlacedAtUtc,
    IReadOnlyList<OrderLineResponse> Lines);