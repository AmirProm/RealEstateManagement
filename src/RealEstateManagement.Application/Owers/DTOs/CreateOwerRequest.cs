namespace RealEstateManagement.Application.Owners.DTOs;

public sealed record CreateOwnerRequest(
    string FullName,
    string PhoneNumber
);