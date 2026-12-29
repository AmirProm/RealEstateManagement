using Microsoft.EntityFrameworkCore;
using RealEstateManagement.Domain.Entities;
using RealEstateManagement.Infrastructure.Persistence.Configurations;

namespace RealEstateManagement.Infrastructure.Persistence;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Owner> Owners => Set<Owner>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(
            new OwnerConfiguration());
    }
}