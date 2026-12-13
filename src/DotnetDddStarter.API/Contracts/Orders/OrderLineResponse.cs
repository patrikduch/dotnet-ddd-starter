namespace DotnetDddStarter.API.Contracts.Orders;

public sealed record OrderLineResponse(
    string ProductSku,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal);
