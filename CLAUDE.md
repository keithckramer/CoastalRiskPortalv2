# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**Coastal Risk Portal v2** is an ASP.NET Core 8.0 Web API for managing coastal property insurance operations. The system handles Buildings, Policies, and Claims for properties at risk from coastal hazards (hurricanes, flooding, wind damage, etc.).

## Technology Stack

- **Framework**: ASP.NET Core 8.0 Web API
- **Database**: SQL Server with Entity Framework Core 8.0.22
- **ORM**: Entity Framework Core (Code-First migrations)
- **API Documentation**: Swagger/Swashbuckle
- **Frontend Integration**: CORS configured for Vite dev server (http://localhost:5173)

## Development Commands

### Build & Run
```bash
# Build the solution
dotnet build CoastalRiskPortalv2.sln

# Run the API (development mode)
dotnet run --project CoastalRiskPortalv2/CoastalRiskPortalv2.csproj

# The API will be available at:
# - https://localhost:5001 (HTTPS)
# - http://localhost:5000 (HTTP)
# - Swagger UI: https://localhost:5001/swagger
```

### Database Management
```bash
# Add a new migration
dotnet ef migrations add <MigrationName> --project CoastalRiskPortalv2/CoastalRiskPortalv2.csproj

# Update database
dotnet ef database update --project CoastalRiskPortalv2/CoastalRiskPortalv2.csproj

# Drop database (clean slate)
dotnet ef database drop --project CoastalRiskPortalv2/CoastalRiskPortalv2.csproj
```

**Note**: The application uses `Database.EnsureCreated()` and automatic seeding on startup (see Program.cs:31-36), so the database will be created automatically when you run the application.

## Architecture Overview

### Domain Model (Domain/)

The core domain consists of three main entities with rich domain models:

1. **Building** (`Domain/Building.cs`)
   - Represents insured properties with physical characteristics
   - Key attributes: location, construction details, flood zones, risk features
   - Navigation: One-to-many relationship with Policies

2. **Policy** (`Domain/Policy.cs`)
   - Insurance policies with comprehensive coverage and financial details
   - Key attributes: coverage limits, deductibles, premiums, policy status
   - Navigation: Belongs to Building, has many Claims
   - Supports policy lifecycle: Quote → Bound → Active → Expired/Cancelled

3. **Claim** (`Domain/Claim.cs`)
   - Loss events and claim processing
   - Key attributes: loss type, financial details, adjuster info, status workflow
   - Navigation: Belongs to Policy
   - Tracks claim lifecycle: Reported → Under Review → Approved → Closed/Denied

**Design Pattern**: Rich domain models with extensive enums for type safety. All entities follow similar structure:
- Identity fields
- Business data grouped by concern (e.g., "Loss Event Information", "Financial Information")
- Navigation properties to related entities
- Metadata (CreatedDate, LastModifiedDate, IsActive)

### Data Access (Persistence/)

- **CoastalRiskDbContext** (`Persistence/CoastalRiskDbContext.cs`): EF Core DbContext with three DbSets
- **Connection String**: Configured in appsettings.json, defaults to LocalDB
- **Seeding**: `Infrastructure/DbSeeder.cs` provides sample data on first run

### API Layer (Controllers/)

- **RenewalsController** (`Controllers/RenewalsController.cs`): Example endpoint showing:
  - Query patterns with Include() for eager loading
  - Projection to DTOs
  - EF.Functions for database-specific operations (DateDiffDay)

**Controller Pattern**:
- Inject CoastalRiskDbContext via constructor
- Use async/await with EF Core's ToListAsync()
- Return ActionResult<T> with Ok() results
- Project to DTOs (Dto/ folder) rather than returning domain entities directly

### Application Startup (Program.cs)

Key configuration in Program.cs:
1. DbContext registration with SQL Server provider
2. CORS policy for Vite frontend (port 5173)
3. Swagger enabled in Development
4. Database creation and seeding on startup (lines 31-36)

## Code Conventions

### Entity Framework Patterns
- Use `Include()` for eager loading related entities
- Always use async/await (ToListAsync, FirstOrDefaultAsync, etc.)
- Project to DTOs in Select() before materializing queries
- Navigation properties use `= null!` for non-nullable references or `= new List<T>()` for collections

### Enum Usage
- All enum-based properties have corresponding enum types defined at bottom of entity files
- Enums use explicit integer values (e.g., `Active = 1, Inactive = 2`)
- Always include `Other = 99` as fallback option

### Nullable Reference Types
- Enabled project-wide (`<Nullable>enable</Nullable>`)
- String properties default to `= string.Empty`
- Reference navigation properties use `= null!` when required by relationship

## Database Connection

Default connection string in appsettings.json:
```
Server=(localdb)\\MSSQLLocalDB;Database=CoastalRiskDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

This uses SQL Server LocalDB (development instance). For production, update the connection string in appsettings.json or use environment variables/secrets.

## API Endpoints

Current endpoints:
- `GET /api/renewals?days=60` - Retrieve upcoming policy renewals

The API uses conventional ASP.NET Core routing: `[Route("api/[controller]")]`

## CORS Configuration

The API is configured to accept requests from:
- `http://localhost:5173` (Vite development server)

To add more origins, modify the CORS policy in Program.cs:20-28.
