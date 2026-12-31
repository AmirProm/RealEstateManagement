using RealEstateManagement.Application.Owners.DTOs;

namespace RealEstateManagement.Application.Owners.Interfaces;

public interface IOwnerService
{
    Task<OwnerDto> CreateAsync(
        CreateOwnerRequest request,
        CancellationToken cancellationToken);

    Task<OwnerDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<OwnerDto>> GetAllAsync(
        CancellationToken cancellationToken);
}