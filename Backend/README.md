# Student CRM Backend

> **How this project was built:** This repository was created end-to-end with local AI models — **Basalt** (a performance-focused CUDA 13 fork of Strata inference engine) running **Qwen4-35B-A3B** on an NVIDIA Blackwell RTX 5070 (12 GB VRAM + 32 GB system RAM), driven through the **Pi (pi.dev) coding agent harness**. The instructions below document the exact setup and workflow so you can reproduce it.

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
- User authentication (JWT login/register, PBKDF2-SHA256 password hashes)

## Authentication

Login accounts live in the `Users` table (EF Core `User` entity + Liquibase `create-users-table` changeSet, both in `StudentCrm.Infrastructure`). Passwords are stored only as PBKDF2-SHA256 hashes; tokens are JWTs (issuer/audience `StudentCrm`, 60-minute expiry). Configure `Jwt:Secret` (>= 32 bytes) — a dev-only fallback is used in Development.

Endpoints (`api/auth`):

- `POST /api/auth/register` — create a user (Student role), returns a token
- `POST /api/auth/login` — log in, returns a token
- `GET /api/auth/me` — current user from the Bearer token

Sample users (seeded on startup and in `Database/seed/seed.sql`; **development only** — change these passwords):

| Username | Password | Role |
|----------|----------|------|
| `admin` | `Admin123!` | Admin |
| `sarah.mitchell` | `Password123!` | Instructor |
| `alice.johnson` | `Password123!` | Student |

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

---

## How to Reproduce the Local AI Setup

This section explains how the codebase was generated using local models. Inference engine progression used during development: `ollama -> llama.cpp -> basalt` (basalt was fastest).

### 1. Start the Basalt server (recommended)

Basalt is a performance-focused fork of Strata rebuilt for NVIDIA Blackwell GPUs (RTX 50-series) running CUDA 13. From `C:\Tools\basalt`:

```powershell
# Download the model (one time)
uv tool run --from huggingface-hub hf download jesdga/Qwen4-35B-A3B-Basalt Qwen4-35B-A3B-NVFP4.basalt --local-dir models

# Start the server
.\bin\basalt.exe serve --config basalt_config.json

# Optional: with thinking/reasoning support
.\bin\basalt.exe serve --config basalt_config.json --reasoning-budget-tokens 4096
```

Verify GPU availability with `nvidia-smi`.

### 2. Configure Pi to use Basalt

Edit Pi settings (run from **command prompt**, not PowerShell):

```powershell
code ~/.pi/agent/settings.json
```

```json
{
  "defaultProvider": "basalt",
  "defaultModel": "qwen4"
}
```

Then start Pi:

```powershell
pi --provider basalt --model qwen4
```

### 3. Alternative: llama.cpp server (Qwen3-Coder 30B-A3B)

Install with `winget install llama.cpp` (note: the winget package ships the Vulkan backend, not CUDA). Start the server with selective MoE offloading — keep attention layers and KV cache in VRAM, park inactive experts in system RAM:

```powershell
.\llama-server.exe `
  -hf unsloth/Qwen3-Coder-30B-A3B-Instruct-GGUF:Q4_K_M `
  -ngl 99 `
  --cpu-moe `
  -c 131072 `
  -n -1 `
  -fa on `
  --cache-type-k q8_0 --cache-type-v q8_0 `
  --temp 0.7 --top-p 0.8 --top-k 20 --repeat-penalty 1.05 `
  --jinja
```

A smaller-context variant (12 GB VRAM / 32 GB RAM) with expert offload:

```powershell
.\llama-server.exe `
  -hf unsloth/Qwen3-Coder-30B-A3B-Instruct-GGUF:Q4_K_M `
  -ngl 999 `
  --n-cpu-moe 28 `
  -c 32768 `
  -n -1 `
  -np 1 `
  -fa on `
  -ctk q8_0 -ctv q8_0 `
  --jinja `
  --host 127.0.0.1 `
  --port 8081
```

Register the provider in `~/.pi/agent/models.json` (run via command prompt):

```json
{
  "$schema": "https://pi.dev",
  "providers": {
    "llama-cpp": {
      "baseUrl": "http://127.0.0.1:9931/v1",
      "api": "openai-completions",
      "apiKey": "none",
      "compat": {
        "supportsDeveloperRole": false,
        "supportsReasoningEffort": false
      },
      "models": [
        {
          "id": "Qwen3-Coder-30B-A3B-Instruct",
          "name": "Qwen3 Coder 30B-A3B (llama.cpp)",
          "input": ["text"],
          "reasoning": false,
          "contextWindow": 131072,
          "maxTokens": 131072,
          "cost": { "input": 0, "output": 0, "cacheRead": 0, "cacheWrite": 0 }
        }
      ]
    }
  }
}
```

Run Pi against it:

```powershell
pi --model llama-cpp/Qwen3-Coder-30B-A3B-Instruct
```

### 4. Pi harness configuration

- `~/.pi/agent/APPEND_SYSTEM.md` and `~/.pi/agent/AGENTS.md` — small system-prompt files (run `code` from command prompt, not PowerShell). Keep them lean (~150-line file rule) so prefill stays fast on local GPUs.
- Useful extensions: `pi-web-access`, `pi-subagents-lite`, and a memory extension.
- Codebase indexing: `/cbstatus` (verify readiness), `/cbindex` (build index), `/cbrouter enforce` (prioritize index over broad file reads).
- Session hygiene: `/compact` and `/clear` between steps; Ctrl+O toggles tool output, Ctrl+T toggles thinking blocks.
- Tune `contextWindow` / `maxTokens` in `models.json` to match the server (e.g. `contextWindow: 65536` matches `-c 65536` on llama-server).

### 5. Troubleshooting truncated responses

If Pi responses get cut off mid-write:

- `finish_reason: length` in the server log → server hit `n_predict`/`maxTokens` or filled the `-c` context. Raise both `-c` and `maxTokens` in `models.json`.
- `finish_reason: stop` but broken JSON → the model looped; use `--repeat-penalty 1.05`.
- Enable Flash Attention (`-fa on`) and q8_0 KV cache quantization (`--cache-type-k q8_0 --cache-type-v q8_0`).
- Avoid thinking/reasoning models for file edits — use a non-thinking instruct model with `reasoning: false` so all tokens go to tool calls.

## AI Prompting Workflow

The codebase was built by feeding Pi small, bounded prompts sequentially so it writes files immediately instead of looping:

1. **Scaffold** — `dotnet new` commands to create the Clean Architecture solution (Domain, Application, Infrastructure, Api) and wire project references.
2. **Domain first** — create entities one step at a time (AcademicYear, GradeLevel, Instructor, ClassSection, Enrollment, AttendanceRecord, GradeEntry), one file at a time, each under 150 lines.
3. **Persistence** — EF Core + Npgsql `AppDbContext` configuration, unique indexes, PostgreSQL cascade behaviors.
4. **Business rules** — enrollment capacity, attendance thresholds (AtRisk below 75%), grade promotion policy, instructor schedule conflicts — each rule set in its own prompt.
5. **Endpoints** — one bounded prompt per resource (Instructors, Classes, Attendance bulk marking, Grades, Promotion) to keep each endpoint file under 150 lines.
6. **Tests** — `dotnet test` loop after each rule set, fixing failures before moving on.

Practical hybrid workflow: use the local model as the daily driver, and switch `/model` in Pi to a cloud frontier model only for major architectural planning or when local execution fails twice on the same problem.