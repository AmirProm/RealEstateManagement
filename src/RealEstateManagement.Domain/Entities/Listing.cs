using System;
using RealEstateManagement.Domain.ValueObjects;
using RealEstateManagement.Domain.Enums;

namespace RealEstateManagement.Domain.Entities;

public class Listing
{
    public Guid Id { get; private init; }

    public Guid PropertyId { get; private init; }

    public ListingType Type { get; private init; }

    public ListingStatus Status { get; private set; }
        = ListingStatus.Active;

    public DateTimeOffset CreatedAt { get; private init; }

    public Guid CreatedById { get; private init; }

    public decimal? SalePrice { get; private set; }

    public decimal? DepositAmount { get; private set; }

    public decimal? MonthlyRent { get; private set; }

    public ListingCode Code { get; private init; }

    public Listing(
        Guid propertyId,
        ListingType type,
        Guid createdById,
        long listingNumber,
        decimal? salePrice,
        decimal? depositAmount,
        decimal? monthlyRent)
    {
        if (propertyId == Guid.Empty)
        {
            throw new ArgumentException(
                "Property ID cannot be empty.",
                nameof(propertyId));
        }

        if (createdById == Guid.Empty)
        {
            throw new ArgumentException(
                "Creator ID cannot be empty.",
                nameof(createdById));
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(
                nameof(type),
                type,
                "Invalid listing type.");
        }

        Id = Guid.NewGuid();
        PropertyId = propertyId;
        Type = type;
        Code = new ListingCode(type,listingNumber);
        CreatedAt = DateTimeOffset.UtcNow;
        CreatedById = createdById;

        UpdatePricing(
            salePrice,
            depositAmount,
            monthlyRent);
    }

    public void UpdatePricing(
        decimal? salePrice,
        decimal? depositAmount,
        decimal? monthlyRent)
    {
        EnsureActive();

        if (Type == ListingType.Sale)
        {
            if (salePrice is null or <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(salePrice),
                    salePrice,
                    "Sale price must be greater than zero.");
            }

            if (depositAmount is not null ||
                monthlyRent is not null)
            {
                throw new ArgumentException(
                    "A sale cannot have a deposit or monthly rent.");
            }
        }
        else if (Type == ListingType.Rent)
        {
            if (salePrice is not null)
            {
                throw new ArgumentException(
                                    "A rental cannot have a sale price.",
                                    nameof(salePrice));
            }

            if (depositAmount is null or < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(depositAmount),
                    depositAmount,
                    "Deposit must be zero or greater.");
            }

            if (monthlyRent is null or < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(monthlyRent),
                    monthlyRent,
                    "Monthly rent must be zero or greater.");
            }

            if (depositAmount == 0 && monthlyRent == 0)
            {
                throw new ArgumentException(
                    "Deposit and monthly rent cannot both be zero.");
            }
        }
        else
        {
            throw new InvalidOperationException(
                "No pricing rules exist for this listing type.");
        }

        SalePrice = salePrice;
        DepositAmount = depositAmount;
        MonthlyRent = monthlyRent;
    }

    public void MarkAsSold()
    {
        EnsureActive();

        if (Type != ListingType.Sale)
        {
            throw new InvalidOperationException(
                "Only sale listings can be marked as sold.");
        }

        Status = ListingStatus.Sold;
    }

    public void MarkAsRented()
    {
        EnsureActive();

        if (Type != ListingType.Rent)
        {
            throw new InvalidOperationException(
                "Only rental listings can be marked as rented.");
        }

        Status = ListingStatus.Rented;
    }

    public void Withdraw()
    {
        EnsureActive();

        Status = ListingStatus.Withdrawn;
    }

    public void Archive()
    {
        EnsureActive();

        Status = ListingStatus.Archived;
    }

    private void EnsureActive()
    {
        if (Status != ListingStatus.Active)
        {
            throw new InvalidOperationException(
                $"Listing is already {Status}.");
        }
    }
}