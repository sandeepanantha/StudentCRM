# Student CRM Backend

This is a .NET 10 backend application for a Student CRM system with the following features:

- ASP.NET Core Web API
- PostgreSQL database with Entity Framework Core
- Clean architecture with separate layers (API, Application, Domain, Infrastructure)
- Docker support for containerized deployment
- OpenAPI/Swagger documentation
- Automatic database schema creation

## Architecture Overview

The application follows a clean architecture pattern with the following layers:

1. **StudentCrm.Api** - The presentation layer that exposes the API endpoints
2. **StudentCrm.Application** - The application layer containing business logic and use cases
3. **StudentCrm.Domain** - The domain layer with entities and interfaces
4. **StudentCrm.Infrastructure** - The infrastructure layer with data access implementations

## Architecture Diagram

```mermaid
graph TD
    %% External Systems
    subgraph ExternalSystems
        A[Client Application] --> B(API Gateway/Router)
        B --> C[API Layer]
    end

    %% API Layer
    subgraph ApiLayer
        C[StudentCrm.Api] --> D[Controllers/Endpoints]
        D --> E[Application Services]
    end

    %% Application Layer
    subgraph ApplicationLayer
        E --> F[Use Cases/Commands]
        F --> G[Application Services]
        G --> H[Domain Layer]
    end

    %% Domain Layer
    subgraph DomainLayer
        H --> I[Entities]
        H --> J[Value Objects]
        H --> K[Interfaces]
    end

    %% Infrastructure Layer
    subgraph InfrastructureLayer
        L[StudentCrm.Infrastructure] --> M[Repositories]
        M --> N[Database Context]
        N --> O[PostgreSQL]
        M --> P[External Services]
    end

    %% Dependencies
    E -.-> L
    G -.-> K
    I -.-> K
    J -.-> K
    D -.-> F
    F -.-> G

    %% Data Flow
    C -->|Requests| E
    E -->|Business Logic| G
    G -->|Domain Entities| H
    H -->|Interfaces| K
    K -->|Implementations| M
    M -->|Data Access| N
    N -->|Database| O

    style A fill:#e1f5fe,stroke:#000
    style B fill:#b3e5fc,stroke:#000
    style C fill:#81d4fa,stroke:#000
    style D fill:#4fc3f7,stroke:#000
    style E fill:#29b6f6,stroke:#000
    style F fill:#039be5,stroke:#000
    style G fill:#0288d1,stroke:#000
    style H fill:#0277bd,stroke:#000
    style I fill:#01579b,stroke:#000
    style J fill:#014f86,stroke:#000
    style K fill:#01375c,stroke:#000
    style L fill:#f5f5f5,stroke:#000
    style M fill:#e0e0e0,stroke:#000
    style N fill:#bdbdbd,stroke:#000
    style O fill:#9e9e9e,stroke:#000
    style P fill:#757575,stroke:#000
```

## Getting Started

Please refer to the [Backend Startup Documentation](./BACKEND_STARTUP.md) for detailed instructions on how to start and run the backend application.

## Features

- Manage instructors
- Manage class sections
- Track attendance
- Record grade entries
- Promote students

## Prerequisites

- .NET 10 SDK
- Docker (for containerized deployment)
- PostgreSQL database

## API Documentation

The API includes Swagger/OpenAPI documentation available at:
- HTTP: `http://localhost:8090/swagger` (when running with Docker)
- HTTP: `http://localhost:5039/swagger` (when running locally)
- HTTPS: `https://localhost:7117/swagger` (when running locally with HTTPS)

## Deployment

The application can be deployed using Docker with the provided `docker-compose.yml` file, which will automatically set up a PostgreSQL database and the API application.