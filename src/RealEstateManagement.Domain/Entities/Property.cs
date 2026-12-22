using System;

namespace RealEstateManagement.Domain.Entities;

public class Property
{
    public Guid Id { get; private init; } = Guid.NewGuid();
    public decimal Area { get; private set; }
    public int BedroomCount { get; private set; }
    public bool HasElevator { get; private set; }

    public Property(decimal area, int bedroomCount, bool hasElevator)
    {
        UpdateDetails(area, bedroomCount, hasElevator);
    }

    public void UpdateDetails(decimal area, int bedroomCount, bool hasElevator)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(area);
        ArgumentOutOfRangeException.ThrowIfNegative(bedroomCount);

        Area = area;
        BedroomCount = bedroomCount;
        HasElevator = hasElevator;
    }
}