namespace DotnetDddStarter.Controllers;

using DotnetDddStarter.Application.Orders;
using DotnetDddStarter.Domain.Orders;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// Controller = THIN HTTP layer. It:
///   - maps HTTP to a command,
///   - delegates to an application handler,
///   - maps the result back to an HTTP response.
///
/// It MUST NOT contain business logic.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class OrdersController : ControllerBase
{
    private readonly PlaceOrderHandler _placeOrder;
    private readonly IOrderRepository _orders;

    public OrdersController(PlaceOrderHandler placeOrder, IOrderRepository orders)
    {
        _placeOrder = placeOrder;
        _orders = orders;
    }

    [HttpPost]
    public async Task<IActionResult> Place([FromBody] PlaceOrderCommand cmd, CancellationToken ct)
    {
        try
        {
            var id = await _placeOrder.HandleAsync(cmd, ct);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
        catch (ArgumentException ex) { return BadRequest(new { error = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { error = ex.Message }); }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var order = await _orders.GetByIdAsync(new OrderId(id), ct);
        if (order is null) return NotFound();

        return Ok(new
        {
            id = order.Id.Value,
            customerId = order.CustomerId,
            status = order.Status.ToString(),
            currency = order.Currency,
            total = order.Total.Amount,
            placedAtUtc = order.PlacedAtUtc,
            lines = order.Lines.Select(l => new
            {
                l.ProductSku,
                l.Quantity,
                unitPrice = l.UnitPrice.Amount,
                lineTotal = l.LineTotal.Amount
            })
        });
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken ct)
    {
        var orders = await _orders.ListAsync(ct);
        return Ok(orders.Select(o => new
        {
            id = o.Id.Value,
            status = o.Status.ToString(),
            total = o.Total.Amount,
            currency = o.Currency
        }));
    }
}
