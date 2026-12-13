namespace DotnetDddStarter.API.Mappers;

using DotnetDddStarter.API.Contracts.Orders;
using DotnetDddStarter.Domain.Orders;

public static class OrderMappers
{
    public static OrderResponse ToResponse(this Order order) => new(
        Id: order.Id.Value,
        CustomerId: order.CustomerId,
        Status: order.Status.ToString(),
        Currency: order.Currency,
        Total: order.Total.Amount,
        PlacedAtUtc: order.PlacedAtUtc,
        Lines: order.Lines.Select(ToResponse).ToList());

    public static OrderLineResponse ToResponse(this OrderLine line) => new(
        ProductSku: line.ProductSku,
        Quantity: line.Quantity,
        UnitPrice: line.UnitPrice.Amount,
        LineTotal: line.LineTotal.Amount);

    public static OrderSummaryResponse ToSummaryResponse(this Order order) => new(
        Id: order.Id.Value,
        Status: order.Status.ToString(),
        Total: order.Total.Amount,
        Currency: order.Currency);
}