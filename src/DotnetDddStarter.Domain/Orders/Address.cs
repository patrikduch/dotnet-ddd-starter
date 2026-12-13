namespace DotnetDddStarter.Domain.Orders;

using DotnetDddStarter.Domain.SharedKernel;

/// <summary>
/// Another Value Object. Immutable, equality by value.
/// Great candidate to centralize address-format validation.
/// </summary>
public sealed class Address : ValueObject
{
    public string Street { get; }
    public string City { get; }
    public string Country { get; }
    public string PostalCode { get; }

    public Address(string street, string city, string country, string postalCode)
    {
        if (string.IsNullOrWhiteSpace(street)) throw new ArgumentException("Street required.");
        if (string.IsNullOrWhiteSpace(city)) throw new ArgumentException("City required.");
        if (string.IsNullOrWhiteSpace(country)) throw new ArgumentException("Country required.");
        if (string.IsNullOrWhiteSpace(postalCode)) throw new ArgumentException("Postal code required.");

        Street = street;
        City = city;
        Country = country;
        PostalCode = postalCode;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return Country;
        yield return PostalCode;
    }
}
