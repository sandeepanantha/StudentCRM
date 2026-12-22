# Database Migration Scripts

This directory contains database migration scripts for the Student CRM system.

## Migration Files

| Migration | Description |
|-----------|-------------|
| `InitialCreate` | Baseline schema: all tables, including `Users` (with unique indexes on `Username`/`Email`). |

The migration files are generated automatically by EF Core and should not be modified manually.

## Migration Commands

To create a new migration:
```bash
dotnet ef migrations add <MigrationName> --project StudentCrm.Infrastructure
```

To update the database:
```bash
dotnet ef database update --project StudentCrm.Infrastructure
```

> Note: the API currently creates the schema on startup via `EnsureCreated()` and seeds sample login accounts; EF migrations are the version-controlled alternative. Liquibase (`../Database/changelog.xml`) mirrors the same schema.