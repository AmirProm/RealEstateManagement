using RealEstateManagement.Domain.Entities;

namespace RealEstateManagement.Application.Owners.Interfaces;

public interface IOwnerRepository
{
    Task AddAsync(
        Owner owner,
        CancellationToken cancellationToken);

    Task<Owner?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<Owner>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<bool> ExistsByPhoneNumberAsync(
        string phoneNumber,
        CancellationToken cancellationToken);

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken);
}