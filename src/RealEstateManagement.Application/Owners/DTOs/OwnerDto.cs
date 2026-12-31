namespace RealEstateManagement.Application.Owners.DTOs;

public sealed record OwnerDto(
    Guid Id,
    string FullName,
    string PhoneNumber
);