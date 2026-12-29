using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RealEstateManagement.Domain.Entities;
using RealEstateManagement.Domain.ValueObjects;

namespace RealEstateManagement.Infrastructure.Persistence.Configurations;

public sealed class OwnerConfiguration
    : IEntityTypeConfiguration<Owner>
{
    public void Configure(EntityTypeBuilder<Owner> builder)
    {
        builder.ToTable("Owners");

        builder.HasKey(owner => owner.Id);

        builder.Property(owner => owner.Id)
            .ValueGeneratedNever();

        builder.Property(owner => owner.FullName)
            .IsRequired();

        builder.Property(owner => owner.PhoneNumber)
            .HasConversion(
                phone => phone.Value,
                value => new PhoneNumber(value))
            .HasMaxLength(11)
            .IsRequired();
    }
}