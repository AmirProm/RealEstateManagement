using System;
using System.Diagnostics.CodeAnalysis;
using RealEstateManagement.Domain.ValueObjects;

namespace RealEstateManagement.Domain.Entities;

public class Owner
{
    public Guid Id { get; private init; } = Guid.NewGuid();

    public string FullName { get; private set; }

    public PhoneNumber PhoneNumber { get; private set; }

    public Owner(string fullName, PhoneNumber phoneNumber)
    {
        UpdateDetails(fullName, phoneNumber);
    }

    [MemberNotNull(nameof(FullName), nameof(PhoneNumber))]
    public void UpdateDetails(
        string fullName,
        PhoneNumber phoneNumber)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fullName);

        ArgumentNullException.ThrowIfNull(phoneNumber);

        FullName = fullName.Trim();

        PhoneNumber = phoneNumber;
    }
}