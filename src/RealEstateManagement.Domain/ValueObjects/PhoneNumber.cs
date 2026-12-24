using System;
using System.Linq;

namespace RealEstateManagement.Domain.ValueObjects;

public sealed record PhoneNumber  //sealed اجازه نمیده کلاس دیکیی ازش ارثبری کنه
{
    public string Value { get; }

    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Phone number is required.",
                nameof(value));
        }

        value = value.Trim();

        if (value.Length != 11)
        {
            throw new ArgumentException(
                "Phone number must be exactly 11 digits.",
                nameof(value));
        }

        if (!value.StartsWith("09", StringComparison.Ordinal))
        {
            throw new ArgumentException(
                "Phone number must start with 09.",
                nameof(value));
        }

        if (!value.All(c => char.IsAsciiDigit(c)))
        {
            throw new ArgumentException(
                "Phone number must contain only digits 0-9.",
                nameof(value));
        }

        Value = value;
    }

    public override string ToString() => "PhoneNumber [redacted]";
}