RealEstateManagement
A real estate management project built with ASP.NET Core Web API and .NET 10.
Current Project Structure
The solution is organized into separate layers:
RealEstateManagement.API – API entry point and HTTP request pipeline.
RealEstateManagement.Application – Application layer.
RealEstateManagement.Domain – Core domain entities, enums, and value objects.
RealEstateManagement.Infrastructure – Infrastructure layer and database integration.
Current Domain Model
Property – Stores property details such as area, bedroom count, and elevator availability.
Listing – Represents a sale or rental listing, including its pricing and status.
PhoneNumber – A value object for validating Iranian mobile phone numbers.
Listings currently support sale and rental types, with statuses for active, sold, rented, withdrawn, and archived.
Technologies
.NET 10
ASP.NET Core Web API
Entity Framework Core 10
PostgreSQL
Npgsql
Project Status
The project is under development. This README describes the current repository structure and implemented domain model.