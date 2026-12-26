using System;
using RealEstateManagement.Domain.Enums;

namespace RealEstateManagement.Domain.ValueObjects;

public sealed record ListingCode
{
    public string Value { get; }

    public ListingCode(ListingType type, long number)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(number);

        var prefix = type switch
        {
            ListingType.Sale => "S",
            ListingType.Rent => "R",

            _ => throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Invalid listing type.")
        };

        Value = $"{prefix}-{number:D4}";
    }

    public override string ToString()
    {
        return Value;
    }
}