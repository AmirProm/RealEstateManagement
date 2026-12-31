using Microsoft.EntityFrameworkCore;
using RealEstateManagement.Infrastructure.Persistence;
using RealEstateManagement.Application.Owners.Interfaces;
using RealEstateManagement.Application.Owners.Services;
using RealEstateManagement.Infrastructure.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration
    .GetConnectionString("RealEstate");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    if (string.IsNullOrWhiteSpace(connectionString))
    {
        throw new InvalidOperationException(
            "ConnectionStrings:RealEstate is missing.");
    }

    options.UseNpgsql(connectionString);
});

builder.Services.AddScoped<IOwnerRepository, OwnerRepository>();

builder.Services.AddScoped<IOwnerService, OwnerService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
