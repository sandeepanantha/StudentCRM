# Database Migration Scripts

This directory contains database migration scripts for the Student CRM system.

## Migration Commands

To create a new migration:
```bash
dotnet ef migrations add InitialCreate --project StudentCrm.Infrastructure
```

To update the database:
```bash
dotnet ef database update --project StudentCrm.Infrastructure
```

## Migration Files

The migration files are generated automatically by EF Core and should not be modified manually.