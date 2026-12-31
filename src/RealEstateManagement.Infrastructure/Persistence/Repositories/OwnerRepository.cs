using Microsoft.EntityFrameworkCore;
using RealEstateManagement.Application.Owners.Interfaces;
using RealEstateManagement.Domain.Entities;
using RealEstateManagement.Domain.ValueObjects;

namespace RealEstateManagement.Infrastructure.Persistence.Repositories;

public sealed class OwnerRepository(AppDbContext context)
    : IOwnerRepository
{
    public async Task AddAsync(
        Owner owner,
        CancellationToken cancellationToken)
    {
        await context.Owners.AddAsync(
            owner,
            cancellationToken);
    }

    public async Task<Owner?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await context.Owners
            .SingleOrDefaultAsync(
                owner => owner.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Owner>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await context.Owners
            .AsNoTracking()
            .OrderBy(owner => owner.FullName)
            .ThenBy(owner => owner.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByPhoneNumberAsync(
        string phoneNumber,
        CancellationToken cancellationToken)
    {
        var phone = new PhoneNumber(phoneNumber);

        return await context.Owners
            .AnyAsync(
                owner => owner.PhoneNumber == phone,
                cancellationToken);
    }

    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken)
    {
        return await context.SaveChangesAsync(
            cancellationToken);
    }
}