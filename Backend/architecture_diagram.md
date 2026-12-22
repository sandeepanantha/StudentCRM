# Student CRM Backend Architecture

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