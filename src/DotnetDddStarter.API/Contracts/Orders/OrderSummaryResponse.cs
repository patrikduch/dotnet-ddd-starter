namespace DotnetDddStarter.API.Contracts.Orders;

public sealed record OrderSummaryResponse(
    Guid Id,
    string Status,
    decimal Total,
    string Currency);