namespace DotnetDddStarter.Domain.Orders;

/// <summary>
/// Status represented as an enum for simplicity.
/// In a more advanced model this could be a VO / state machine.
/// </summary>
public enum OrderStatus
{
    Draft = 0,
    Placed = 1,
    Paid = 2,
    Shipped = 3,
    Cancelled = 4
}
