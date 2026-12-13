namespace DotnetDddStarter.Domain.Orders;

using DotnetDddStarter.Domain.SharedKernel;
using System;
using System.Collections.Generic;

/// <summary>
/// Strongly-typed Id — a Value Object.
///
/// Why not just use Guid everywhere?
///  - A method that takes `Guid` can accept ANY id; a method that takes
///    `OrderId` can only accept an order id. The compiler enforces intent.
///  - Reads nicer in the ubiquitous language: new OrderId(...) vs Guid.NewGuid().
/// </summary>
public sealed class OrderId : ValueObject
{
    public Guid Value { get; }

    public OrderId(Guid value)
    {
        if (value == Guid.Empty) throw new ArgumentException("OrderId cannot be empty.");
        Value = value;
    }

    public static OrderId New() => new(Guid.NewGuid());

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value.ToString();
}
