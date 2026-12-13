namespace DotnetDddStarter.Domain.Orders;

using DotnetDddStarter.Domain.SharedKernel;

/// <summary>
/// Money — the textbook Value Object.
///
/// Notice how the business rules ("same currency to add", "non-negative")
/// live here, NOT in a service or controller. That's the essence of a
/// "rich" domain model.
/// </summary>
public sealed class Money : ValueObject
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency)
    {
        if (amount < 0) throw new ArgumentException("Amount cannot be negative.", nameof(amount));
        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3)
            throw new ArgumentException("Currency must be a 3-letter ISO code.", nameof(currency));

        Amount = amount;
        Currency = currency.ToUpperInvariant();
    }

    public static Money Zero(string currency) => new(0m, currency);

    public Money Add(Money other)
    {
        if (other.Currency != Currency)
            throw new InvalidOperationException("Cannot add money of different currencies.");
        return new Money(Amount + other.Amount, Currency);
    }

    public Money Multiply(int qty)
    {
        if (qty < 0) throw new ArgumentException("Quantity cannot be negative.", nameof(qty));
        return new Money(Amount * qty, Currency);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    public override string ToString() => $"{Amount:0.00} {Currency}";
}
