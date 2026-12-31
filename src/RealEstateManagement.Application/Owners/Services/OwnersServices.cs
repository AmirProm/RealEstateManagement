using RealEstateManagement.Application.Owners.DTOs;
using RealEstateManagement.Application.Owners.Interfaces;
using RealEstateManagement.Domain.Entities;
using RealEstateManagement.Domain.ValueObjects;

namespace RealEstateManagement.Application.Owners.Services;

public sealed class OwnerService(IOwnerRepository ownerRepository)
    : IOwnerService
{
    public async Task<OwnerDto> CreateAsync(
        CreateOwnerRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var phoneNumber = new PhoneNumber(request.PhoneNumber);

        var owner = new Owner(
            request.FullName,
            phoneNumber);

        await ownerRepository.AddAsync(
            owner,
            cancellationToken);

        await ownerRepository.SaveChangesAsync(
            cancellationToken);

        return MapToDto(owner);
    }

    public async Task<OwnerDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var owner = await ownerRepository.GetByIdAsync(
            id,
            cancellationToken);

        return owner is null
            ? null
            : MapToDto(owner);
    }

    public async Task<IReadOnlyList<OwnerDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var owners = await ownerRepository.GetAllAsync(
            cancellationToken);

        return owners
            .Select(MapToDto)
            .ToList();
    }

    private static OwnerDto MapToDto(Owner owner)
    {
        return new OwnerDto(
            owner.Id,
            owner.FullName,
            owner.PhoneNumber.Value);
    }
}