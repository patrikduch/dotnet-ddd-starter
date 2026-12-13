namespace DotnetDddStarter.Domain.Orders;

using DotnetDddStarter.Domain.SharedKernel;

/// <summary>
/// OrderLine is an Entity that lives INSIDE the Order aggregate.
///
/// Because it's inside an aggregate, the outside world must not load or
/// modify it directly — they go through the aggregate root (Order).
/// That's why its constructor is `internal`: only the Order class can
/// create lines.
/// </summary>
public sealed class OrderLine : Entity<Guid>
{
    public string ProductSku { get; private set; }
    public int Quantity { get; private set; }
    public Money UnitPrice { get; private set; }

    public Money LineTotal => UnitPrice.Multiply(Quantity);

    internal OrderLine(Guid id, string productSku, int quantity, Money unitPrice) : base(id)
    {
        if (string.IsNullOrWhiteSpace(productSku))
            throw new ArgumentException("Product SKU required.", nameof(productSku));
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.", nameof(quantity));

        ProductSku = productSku;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    internal void IncreaseQuantity(int extra)
    {
        if (extra <= 0) throw new ArgumentException("Extra must be positive.", nameof(extra));
        Quantity += extra;
    }
}
