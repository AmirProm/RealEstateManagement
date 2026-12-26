using System;

namespace RealEstateManagement.Domain.Entities;

public class PropertyOwner
{
    public Guid PropertyId { get; private init; }

    public Guid OwnerId { get; private init; }

    public PropertyOwner(Guid propertyId, Guid ownerId)
    {
        if (propertyId == Guid.Empty)
        {
            throw new ArgumentException(
                "Property ID cannot be empty.",
                nameof(propertyId));
        }

        if (ownerId == Guid.Empty)
        {
            throw new ArgumentException(
                "Owner ID cannot be empty.",
                nameof(ownerId));
        }

        PropertyId = propertyId;
        OwnerId = ownerId;
    }
}