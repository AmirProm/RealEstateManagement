using System;

namespace RealEstateManagement.Domain.ValueObjects;

public sealed record Address
{
    public string Province { get; }

    public string City { get; }

    public string? District { get; }

    public string? Street { get; }

    public string? Alley { get; }

    public string? BuildingNumber { get; }

    public string? UnitNumber { get; }

    public string? AdditionalDetails { get; }

    public Address(
        string province,
        string city,
        string? district = null,
        string? street = null,
        string? alley = null,
        string? buildingNumber = null,
        string? unitNumber = null,
        string? additionalDetails = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(province);
        ArgumentException.ThrowIfNullOrWhiteSpace(city);

        Province = province.Trim();
        City = city.Trim();
        District = Normalize(district);
        Street = Normalize(street);
        Alley = Normalize(alley);
        BuildingNumber = Normalize(buildingNumber);
        UnitNumber = Normalize(unitNumber);
        AdditionalDetails = Normalize(additionalDetails);
    }

    private static string? Normalize(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    public override string ToString()
    {
        return "Address [redacted]";
    }
}