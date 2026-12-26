using System;
using RealEstateManagement.Domain.ValueObjects;
using RealEstateManagement.Domain.Enums;

namespace RealEstateManagement.Domain.Entities;

public class Property
{
    public Guid Id { get; private init; } = Guid.NewGuid();

    public PropertyType Type { get; private set; }

    public decimal Area { get; private set; }

    public int? BedroomCount { get; private set; }

    public int? ConstructionYear { get; private set; }

    public int? FloorNumber { get; private set; }

    public int? TotalFloors { get; private set; }

    public int? TotalUnits { get; private set; }

    public BuildingDirection? Direction { get; private set; }

    public PropertyAmenities Amenities { get; private set; }

    public ParkingType? ParkingType { get; private set; }

    public FlooringType? FlooringType { get; private set; }

    public string? AdditionalAmenities { get; private set; }

    public DeedType? DeedType { get; private set; }

    public DeedStatus? DeedStatus { get; private set; }

    public string? DeedDescription { get; private set; }

    public Address? Address { get; private set; }

    public Property(PropertyType type, decimal area)
    {
        UpdateDetails(type, area);
    }

    public void UpdateDetails(
        PropertyType type,
        decimal area)
    {
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Invalid property type.");
        }

        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(area);

        Type = type;
        Area = area;
    }

    public void UpdateBuildingDetails(
        int? bedroomCount,
        int? constructionYear,
        int? floorNumber,
        int? totalFloors,
        int? totalUnits,
        BuildingDirection? direction)
    {
        if (bedroomCount is < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(bedroomCount));
        }

        if (constructionYear is <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(constructionYear));
        }

        if (totalFloors is <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(totalFloors));
        }

        if (totalUnits is <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(totalUnits));
        }

        if (floorNumber.HasValue &&
            totalFloors.HasValue &&
            floorNumber.Value > totalFloors.Value)
        {
            throw new ArgumentException(
                "Floor number cannot exceed total floors.",
                nameof(floorNumber));
        }

        if (direction.HasValue &&
            !Enum.IsDefined(direction.Value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(direction));
        }

        BedroomCount = bedroomCount;
        ConstructionYear = constructionYear;
        FloorNumber = floorNumber;
        TotalFloors = totalFloors;
        TotalUnits = totalUnits;
        Direction = direction;
    }

    public void UpdateAmenities(
     PropertyAmenities amenities,
     ParkingType? parkingType,
     FlooringType? flooringType,
     string? additionalAmenities = null)
    {
        const PropertyAmenities validAmenities =
            (PropertyAmenities)((1 << 22) - 1);

        if ((amenities & ~validAmenities) != 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amenities));
        }

        if (parkingType.HasValue &&
            !Enum.IsDefined(parkingType.Value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(parkingType));
        }

        if (flooringType.HasValue &&
            !Enum.IsDefined(flooringType.Value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(flooringType));
        }

        Amenities = amenities;
        ParkingType = parkingType;
        FlooringType = flooringType;

        AdditionalAmenities =
            string.IsNullOrWhiteSpace(additionalAmenities)
                ? null
                : additionalAmenities.Trim();
    }

    public void UpdateAddress(Address address)
    {
        ArgumentNullException.ThrowIfNull(address);

        Address = address;
    }

    public void UpdateDeedDetails(
    DeedType? deedType,
    DeedStatus? deedStatus,
    string? deedDescription = null)
    {
        if (deedType.HasValue &&
            !Enum.IsDefined(deedType.Value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(deedType));
        }

        if (deedStatus.HasValue &&
            !Enum.IsDefined(deedStatus.Value))
        {
            throw new ArgumentOutOfRangeException(
                nameof(deedStatus));
        }

        DeedType = deedType;
        DeedStatus = deedStatus;

        DeedDescription = string.IsNullOrWhiteSpace(deedDescription)
            ? null
            : deedDescription.Trim();
    }

/// <summary>  XML Documentation
/// Checks whether the property has the specified amenity.
/// </summary>
    public bool HasAmenity(PropertyAmenities amenity)
    {
        return amenity != PropertyAmenities.None &&
               Amenities.HasFlag(amenity);
    }

}