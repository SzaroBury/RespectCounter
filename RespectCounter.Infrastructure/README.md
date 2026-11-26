# RespectCounter.Infrastructure

Infrastructure implementations for persistence, identity, database initialization, and demo data.

## What belongs here

EF Core context and entity configurations, repositories, Identity/JWT services, migrations, image storage, and seeders belong here. Application use-case decisions do not.

## Dependencies

References `RespectCounter.Application` to implement its contracts. The API composes Infrastructure with Application; Application must not reference Infrastructure.

## Structure and conventions

`RespectDbContext` and `Configurations/` define persistence; `Repositories/` implement data access contracts; `Identity/` handles ASP.NET Core Identity; `Migrations/` tracks the schema; `SeedData/` contains demo seeders and assets.

The API resolves `IDatabaseInitializer` at startup to apply database migrations. Demo seeding is controlled by API startup configuration and runs in Development.

## Extending persistence

1. Update the domain model and its EF configuration as needed.
2. Update the repository implementation behind the existing Application contract, or add a contract there if necessary.
3. Add a migration when the database schema changes.
4. Verify the behavior with application or integration tests.

## Managing migrations

To add migration:   dotnet ef migrations add <migration name> -p RespectCounter.Infrastructure -s RespectCounter.API -c RespectDbContext
To apply migration: dotnet ef database update

## Tests

Integration tests are in `tests/RespectCounter.IntegrationTests` and use SQL Server Testcontainers. See the [root README](../README.md) for commands.
