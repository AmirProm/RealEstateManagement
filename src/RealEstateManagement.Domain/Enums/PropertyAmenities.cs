using System;

namespace RealEstateManagement.Domain.Enums;

[Flags]
public enum PropertyAmenities
{
    None = 0,

    Water = 1 << 0,
    Electricity = 1 << 1,
    Gas = 1 << 2,
    Telephone = 1 << 3,

    Elevator = 1 << 4,
    Storage = 1 << 5,
    Balcony = 1 << 6,

    Cabinets = 1 << 7,
    RangeHood = 1 << 8,
    BuiltInCloset = 1 << 9,

    WaterHeater = 1 << 10,
    CoolingSystem = 1 << 11,
    HeatingSystem = 1 << 12,
    PackageUnit = 1 << 13,

    RemoteControlledDoor = 1 << 14,
    VideoIntercom = 1 << 15,
    SecurityCamera = 1 << 16,

    Yard = 1 << 17,
    Terrace = 1 << 18,
    SwimmingPool = 1 << 19,
    Sauna = 1 << 20,
    Jacuzzi = 1 << 21
}