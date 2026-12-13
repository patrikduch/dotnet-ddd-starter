namespace DotnetDddStarter.Application.Orders;

/// <summary>
/// Command = intent to change state. It's a DTO, not a domain concept.
/// Commands cross the boundary from Api → Application.
/// </summary>
public record PlaceOrderCommand(
    Guid CustomerId,
    string Currency,
    AddressDto ShippingAddress,
    IReadOnlyList<OrderLineDto> Lines);

public sealed record AddressDto(string Street, string City, string Country, string PostalCode);

public sealed record OrderLineDto(string ProductSku, int Quantity, decimal UnitPrice);
