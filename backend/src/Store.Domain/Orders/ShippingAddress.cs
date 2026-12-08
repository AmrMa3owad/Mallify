using Store.Domain.Common;

namespace Store.Domain.Orders;

/// <summary>Where an order is delivered. Immutable value object.</summary>
public sealed record ShippingAddress
{
    public const int FieldMaxLength = 120;

    public ShippingAddress(string fullName, string addressLine, string city, string postalCode, string country, string phone)
    {
        FullName = Guard.NotEmpty(fullName, "Full name", FieldMaxLength);
        AddressLine = Guard.NotEmpty(addressLine, "Address", FieldMaxLength);
        City = Guard.NotEmpty(city, "City", FieldMaxLength);
        PostalCode = Guard.NotEmpty(postalCode, "Postal code", FieldMaxLength);
        Country = Guard.NotEmpty(country, "Country", FieldMaxLength);
        Phone = Guard.NotEmpty(phone, "Phone", FieldMaxLength);
    }

    public string FullName { get; }

    public string AddressLine { get; }

    public string City { get; }

    public string PostalCode { get; }

    public string Country { get; }

    public string Phone { get; }
}
