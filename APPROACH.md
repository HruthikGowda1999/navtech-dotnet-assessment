# Navtech .NET Assessment - Approach Document

## Approach

### Architecture
I implemented Clean Architecture with 4 layers:
- **Domain** — Core entity `EntityFieldConfiguration` with no external dependencies
- **Application** — DTOs, Interfaces, and business logic service
- **Infrastructure** — EF Core, Repository pattern, HttpClient for external sources
- **API** — Controllers, global exception middleware, Swagger

### Endpoint 1 - Get Configuration
1. Fetch fields from Source1 and Source2 in parallel using `Task.WhenAll`
2. Merge both field lists into intermediate output
3. Join with DB configuration using a stored procedure
4. Return final shaped response

### Endpoint 2 - Save Configuration
- Accepts bulk field configurations
- For each field — checks if record exists in DB
- If exists → Update, If not → Insert (Upsert pattern)

### Endpoint 3 - Cleanup Stale Configurations
- Fetches active fields from both sources
- Deletes any DB records whose fields no longer exist in either source
- Ensures DB stays in sync with available fields

## Tech Stack
- .NET 9, ASP.NET Core Web API
- Entity Framework Core 9
- SQL Server LocalDB
- xUnit + Moq + FluentAssertions (7 unit tests)

## Challenges Faced
1. **EF Package version mismatch** — dotnet-ef tool installed version 10.x
   which was incompatible with .NET 9 projects. Fixed by explicitly
   installing version 9.0.0 packages.

2. **Migration not applying** — First migration was created but not applied
   because the database already existed from a previous attempt.
   Fixed by dropping the database and recreating fresh.

3. **LocalDB setup** — No SSMS available, used VS Code mssql extension
   with LocalDB instead of SQL Server Express.

## What Could Be Improved
- Add authentication/authorization
- Add pagination for large entity configurations
- Add caching for external source responses
- Use a proper logging framework like Serilog