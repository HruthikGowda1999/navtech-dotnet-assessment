# Navtech .NET Coding Assessment

A RESTful API built with ASP.NET Core 9 following Clean Architecture principles.

## Architecture
NavtechAssessment/
├── NavtechAssessment.API           → Controllers, Middleware
├── NavtechAssessment.Application   → DTOs, Interfaces, Services
├── NavtechAssessment.Domain        → Entities
├── NavtechAssessment.Infrastructure→ EF Core, Repository, HttpClient
├── NavtechAssessment.MockSource    → Mock External APIs (Source1, Source2)
└── NavtechAssessment.Tests         → Unit Tests (xUnit, Moq, FluentAssertions)

## Tech Stack
- .NET 9, ASP.NET Core Web API
- Entity Framework Core 9 + SQL Server LocalDB
- Clean Architecture
- xUnit + Moq + FluentAssertions

## How to Run
1. Start Mock Source API:
cd NavtechAssessment.MockSource && dotnet run
2. Start Main API:
cd NavtechAssessment.API && dotnet run
3. Open Swagger: `http://localhost:{port}/swagger`

## API Endpoints
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/v1/entityconfiguration/get-configuration-by-name/{entityName}` | Get merged configuration |
| POST | `/api/v1/entityconfiguration/save-configuration` | Bulk upsert configuration |
| DELETE | `/api/v1/entityconfiguration/cleanup/{entityName}` | Remove stale configurations |

## Cleanup Strategy (Question 3)
When fields are removed from Source2, call the DELETE cleanup endpoint.
It fetches current active fields from both sources and deletes any DB
configurations that no longer exist in either source — keeping the DB
always in sync with the available fields.

## Run Tests
dotnet test NavtechAssessment.Tests