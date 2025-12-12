# WamSuperApp Backend

A clean architecture .NET 8 backend solution for WamSuperApp ERP system.

## Project Structure

```
WamSuperApp.Backend/
├── src/
│   ├── WamSuperApp.Api/              # Web API Layer
│   ├── WamSuperApp.Application/      # Business Logic Layer
│   ├── WamSuperApp.Domain/           # Domain Entities Layer
│   └── WamSuperApp.Infrastructure/   # Data Access & Technical Layer
└── WamSuperApp.Backend.sln
```

## Architecture

This solution follows Clean Architecture principles with clear separation of concerns:

- **Domain Layer**: Pure business entities, no dependencies
- **Application Layer**: Business logic, DTOs, interfaces
- **Infrastructure Layer**: EF Core, repositories, caching, external services
- **API Layer**: Controllers, HTTP endpoints, DI configuration

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB or full instance)

### Database Setup

1. Update the connection string in `src/WamSuperApp.Api/appsettings.json` if needed
2. Run migrations:

```powershell
# Create migration
dotnet ef migrations add InitialCreate -p .\src\WamSuperApp.Infrastructure -s .\src\WamSuperApp.Api

# Update database
dotnet ef database update -p .\src\WamSuperApp.Infrastructure -s .\src\WamSuperApp.Api
```

### Running the API

```powershell
dotnet run --project src/WamSuperApp.Api
```

The API will be available at:
- HTTPS: https://localhost:7xxx
- HTTP: http://localhost:5xxx
- Swagger UI: https://localhost:7xxx/swagger

## API Endpoints

### Personnel Management

- `GET /api/personnels` - Get all personnel
- `GET /api/personnels/{id}` - Get personnel by ID
- `POST /api/personnels` - Create new personnel

## Features

- ✅ Clean Architecture with layered design
- ✅ Entity Framework Core with SQL Server
- ✅ Repository pattern
- ✅ In-memory caching
- ✅ Dependency injection
- ✅ Swagger/OpenAPI documentation
- ✅ Logging support
- ✅ Async/await throughout

## Extending the Solution

### Adding a New Module

1. Create entity in `Domain/Entities/`
2. Create DTOs in `Application/DTOs/[ModuleName]/`
3. Create repository interface in `Application/Interfaces/`
4. Implement repository in `Infrastructure/Persistence/Repositories/`
5. Create service interface and implementation in `Application/`
6. Create controller in `Api/Controllers/`
7. Register services in `Api/Program.cs`

## Project Dependencies

```
Api → Application, Infrastructure, Domain
Application → Domain
Infrastructure → Domain, Application
Domain → (no dependencies)
```

**Note**: Infrastructure references Application for interface implementations (e.g., ICacheService).
