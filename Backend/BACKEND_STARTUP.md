# Backend Startup Documentation

This document provides instructions for starting up the Student CRM backend application.

## Project Structure

The backend consists of the following projects:
- `StudentCrm.Api` - The main API project
- `StudentCrm.Application` - Application layer with business logic
- `StudentCrm.Domain` - Domain layer with entities and interfaces
- `StudentCrm.Infrastructure` - Infrastructure layer with data access

## Prerequisites

Before starting the backend, ensure you have:

1. **.NET 10 SDK** installed
2. **Docker** (for containerized deployment) 
3. **PostgreSQL** database (can be run via Docker)

## Method 1: Running with Docker (Recommended)

### Prerequisites
- Docker installed and running

### Steps

1. **Build and start the application:**
   ```bash
   docker-compose up --build
   ```

2. **Access the application:**
   - API will be available at `http://localhost:8090`
   - OpenAPI documentation will be available at `http://localhost:8090/swagger`

3. **Stop the application:**
   ```bash
   docker-compose down
   ```

### Database Setup
The docker-compose file automatically creates and manages a PostgreSQL database with:
- Database name: `studentcrm`
- Username: `postgres`
- Password: `postgres`

## Method 2: Running Locally (Development)

### Prerequisites
- .NET 10 SDK installed
- PostgreSQL database running locally

### Steps

1. **Set up the database:**
   - Ensure PostgreSQL is running locally
   - Create a database named `studentcrm`
   - Update connection string in `appsettings.json` if needed:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=studentcrm;Username=postgres;Password=postgres;"
     }
   }
   ```

2. **Run the application:**
   ```bash
   cd StudentCrm.Api
   dotnet run
   ```

3. **Access the application:**
   - API will be available at `http://localhost:5039` (or `https://localhost:7117` if HTTPS is enabled)
   - OpenAPI documentation will be available at `http://localhost:5039/swagger`

## Environment Variables

The application uses the following environment variables:

- `ConnectionStrings__DefaultConnection` - PostgreSQL connection string
- `ASPNETCORE_ENVIRONMENT` - Environment setting (Development, Production, etc.)
- `Jwt__Secret` (via `JWT_SECRET` in `.env`) - JWT signing secret (>= 32 bytes). Required in Docker Compose: the container defaults to Production, so the dev-only `Jwt:Secret` in `appsettings.Development.json` is not loaded. Without it the API exits with `Jwt:Secret must be configured (at least 32 bytes).` See `.env.example`.

## API Endpoints

The following endpoints are exposed:

- `GET /api/instructors` - Get all instructors
- `GET /api/instructors/{id}` - Get instructor by ID
- `POST /api/instructors` - Create new instructor
- `PUT /api/instructors/{id}` - Update instructor
- `DELETE /api/instructors/{id}` - Delete instructor

- `GET /api/classes` - Get all class sections
- `GET /api/classes/{id}` - Get class section by ID
- `POST /api/classes` - Create new class section
- `PUT /api/classes/{id}` - Update class section
- `DELETE /api/classes/{id}` - Delete class section

- `GET /api/attendance` - Get attendance records
- `POST /api/attendance` - Create new attendance record

- `GET /api/grades` - Get grade entries
- `POST /api/grades` - Create new grade entry

- `GET /api/students/promote` - Promote students

## Development Tips

1. **Hot Reload**: Use `dotnet watch run` for automatic restarts during development
2. **Database Migrations**: The application automatically creates the database schema on startup
3. **Logging**: Check the console output for application logs
4. **OpenAPI**: Swagger UI is available at `/swagger` in Development environment
5. **Launch Settings**: The application includes launch settings for both HTTP and HTTPS with URLs:
   - HTTP: http://localhost:5039
   - HTTPS: https://localhost:7117

## Troubleshooting

### Common Issues

1. **Database connection failed**: Ensure PostgreSQL is running and the connection string is correct
2. **Port already in use**: Change the port in `appsettings.json` or `Dockerfile`
3. **Build errors**: Run `dotnet restore` to restore packages if needed

### Checking Application Health

The application includes health checks that can be accessed at:
- `/health` - Application health status

## Troubleshooting

### Common Issues

1. **Database connection failed**: Ensure PostgreSQL is running and the connection string is correct
2. **Port already in use**: Change the port in `appsettings.json` or `Dockerfile`
3. **Build errors**: Run `dotnet restore` to restore packages if needed

### Checking Application Health

The application includes health checks that can be accessed at:
- `/health` - Application health status