# Database Setup for Student CRM

This directory contains database setup configurations for the Student CRM system, including both Liquibase changelogs and EF Core migration files.

## Database Structure

The database includes the following tables:
- AcademicYears
- GradeLevels
- Students
- Instructors
- ClassSections
- Enrollments
- AttendanceRecords
- GradeEntries
- Users (login accounts: PBKDF2-SHA256 password hashes, JWT auth)

## Using Liquibase

1. Install Liquibase from [https://docs.liquibase.com/home.html](https://docs.liquibase.com/home.html)
2. Update the `liquibase.properties` file with your database connection details
3. Run the deployment script:
   
   ### Linux/macOS:
   ```bash
   ./deploy.sh
   ```
   
   ### Windows (PowerShell):
   ```powershell
   .\deploy.ps1
   ```
   
   Or run Liquibase directly:
   ```bash
   liquibase --property-file=liquibase.properties update
   ```

## Using EF Core Migrations

1. Ensure you have the .NET EF Core tools installed:
   ```bash
   dotnet tool install --global dotnet-ef
   ```

2. Run the following command from the project root:
   ```bash
   dotnet ef migrations add InitialCreate --project ./StudentCrm.Infrastructure
   ```

3. Apply the migration to the database:
   ```bash
   dotnet ef database update --project ./StudentCrm.Infrastructure
   ```

## Database Connection

The default connection string is configured in `appsettings.json`:
```
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=studentcrm;Username=postgres;Password=postgres;"
}
```

## Required Tools

- PostgreSQL 12+
- Liquibase (for database version control)
- .NET SDK 10.0 (for EF Core migrations)

## Setup Steps

1. Make sure PostgreSQL is running
2. Create the database:
   ```sql
   CREATE DATABASE studentcrm;
   ```
3. Run Liquibase to create tables:
   
   ### Linux/macOS:
   ```bash
   ./deploy.sh
   ```
   
   ### Windows (PowerShell):
   ```powershell
   .\deploy.ps1
   ```
4. Alternatively, use EF Core migrations:
   ```bash
   dotnet ef migrations add InitialCreate --project ./StudentCrm.Infrastructure
   dotnet ef database update --project ./StudentCrm.Infrastructure
   ```

## Database Management Scripts

### Reset Database

To reset the database to a clean state:

#### Linux/macOS:
```bash
./reset-db.sh
```

#### Windows (PowerShell):
```powershell
.\reset-db.ps1
```

## Sample Login Accounts

Seeded on API startup and by `seed/seed.sql` (PBKDF2-SHA256 hashes, idempotent inserts). **Development only** — change these passwords:

| Username | Password | Role |
|----------|----------|------|
| `admin` | `Admin123!` | Admin (0) |
| `sarah.mitchell` | `Password123!` | Instructor (1) |
| `alice.johnson` | `Password123!` | Student (2) |

## Testing the Setup

After running either approach, you can verify the tables are created by connecting to the database and running:
```sql
\d
```