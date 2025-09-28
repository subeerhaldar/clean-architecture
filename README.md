# Farming Management System

A sample C# application demonstrating Clean Architecture for managing farming operations.

## Architecture

This project follows Clean Architecture principles with four main layers:

- **Farming.Domain**: Core business entities and value objects
- **Farming.Application**: Use cases, interfaces, DTOs, and application services
- **Farming.Infrastructure**: Data access (EF Core), external APIs, and infrastructure services
- **Farming.WebAPI**: ASP.NET Core Web API with controllers and dependency injection

## Features

- CQRS pattern for commands and queries
- SOLID principles
- Dependency injection
- AutoMapper for object mapping
- FluentValidation for input validation
- Swagger for API documentation

## Entities

- Crop
- Farm
- IrrigationSchedule

## Value Objects

- SoilType
- WeatherCondition

## API Endpoints

- `POST /api/crop` - Plant a new crop
- `GET /api/farm/{id}/status` - Get farm status

## Getting Started

1. Ensure you have .NET 6+ installed
2. Restore packages: `dotnet restore`
3. Run the WebAPI: `dotnet run --project Farming.WebAPI`
4. Access Swagger at `https://localhost:5001/swagger`

## Technologies

- ASP.NET Core
- Entity Framework Core
- MediatR
- AutoMapper
- FluentValidation