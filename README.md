# StudentCRM — Learning Full-Stack Development by Building It

StudentCRM is a full-stack application for managing the day-to-day work of a
school / training programme: instructors, class sections, enrollments,
attendance, grades, and student promotion, with user authentication.

I built it as a **self-learning project**. I did not start with these tools —
I learned them by building this app, one bounded step at a time, and by
working with local AI models through the Pi coding-agent harness. This
README is therefore both the project overview and a record of what I taught
myself along the way.

## What this project is for

StudentCRM exists to answer a practical question: *can I take an idea from
an empty folder to a working, tested, containerised product — using tools
I am learning myself?*

The app itself is a realistic CRUD system with real business rules, not a
toy demo:

- **Instructors** — create, view, update, and delete instructor records.
- **Students & classes** — schedule class sections, assign instructors,
  and enroll students (with capacity, duplicate-enrollment, and
  prerequisite checks).
- **Attendance** — record attendance individually or in bulk for a whole
  class on a given day; students below 75% attendance are flagged as
  at-risk.
- **Grades** — record and query grade entries, including per-student
  final results for an academic year.
- **Promotion** — advance a student to the next grade level, or mark
  them graduated at the final level.
- **Authentication** — JWT login/register (PBKDF2-SHA256 password
  hashes), with Admin / Instructor / Student roles.

## What I learned by building it

### Backend — C# and .NET, learned by doing

| Tool / concept | What I used it for here | Evidence |
|---|---|---|
| **.NET 10 / C#** | The whole API, split into clean-architecture layers | `Backend/StudentCrm.Api`, `Application`, `Domain`, `Infrastructure` |
| **ASP.NET Core Web API** | Controllers, routing, Swagger/OpenAPI, JWT auth | `StudentCrm.Api/Controllers`, `/swagger` |
| **EF Core + Npgsql** | `AppDbContext`, entities, repositories, PostgreSQL persistence | `StudentCrm.Infrastructure` |
| **PostgreSQL 17** | The database, started and seeded by Docker Compose | `docker-compose.yml` |
| **Clean architecture** | Domain rules kept separate from persistence and HTTP | `Domain` → `Application` → `Infrastructure` → `Api` |
| **MSTest** | Unit and integration tests for domain rules and application logic | `Backend/tests/` (incl. Testcontainers for Postgres) |

### Frontend — React and TypeScript

| Tool / concept | What I used it for here | Evidence |
|---|---|---|
| **React 18 + TypeScript** | Pages for Dashboard, Students, Classes, Attendance, Grades, Instructors, Login, and Profile | `FrontEnd/src/` |
| **Vite** | Dev server and build; `/api` is proxied to the backend | `FrontEnd/vite.config.ts` |
| **MUI** | Material UI components, icons, and data grids | `FrontEnd/package.json` |
| **React Router** | Client-side navigation between pages | `FrontEnd/src/App.tsx` |

### Tooling, testing, and deployment

| Tool / concept | What I used it for here | Evidence |
|---|---|---|
| **Docker Compose** | One command brings up Postgres, the API, and the frontend | Root `docker-compose.yml` |
| **Swagger / OpenAPI** | Interactive API documentation at `/swagger` | `StudentCrm.Api` |
| **Postman** | Manual API testing alongside Swagger | `Backend/postman/` |

### Local AI — learned by failure, not by tutorial

The most hands-on part of this project was learning how to run useful
local models on a consumer GPU (RTX 5070, 12 GB VRAM, 32 GB RAM,
Windows) and drive them with Pi (`pi.dev`) — all local, no cloud /
frontier models used for planning, coding, or debugging.

| Stage | What I learned |
|---|---|
| **Ollama** (`bonsai-2:27b`, `qwen2.5-coder:14b`, also tried via Aider) | Fast tokens ≠ reliable agent work: thinking loops, Ollama's hidden 4K context, and blind layer-splitting put whole transformer blocks on the CPU and truncated file writes mid-JSON. |
| **llama.cpp** (`Qwen3-Coder-30B-A3B-Instruct`, Q4_K_M) | Selective MoE offloading (`--cpu-moe` / `--n-cpu-moe`): keep attention and the KV cache in VRAM, park inactive experts in system RAM; Flash Attention + q8_0 KV cache. |
| **Basalt** (CUDA 13, Blackwell) | The fastest setup. First `Qwen4-35B-A3B` (NVFP4, int8 KV cache), then **Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50** (NVFP4 KV cache, DFlash 2 drafter). |
| **Pi harness** | Lean system prompts, small files (< 150 lines), one bounded prompt per step, `/compact` between steps, a codebase index (`/cbstatus`, `/cbindex`, `/cbrouter enforce`) instead of broad file reads, and `dotnet build` / `dotnet test` gates before the next step. |

The core lesson, recorded in [`Backend/LEARNINGS.md`](Backend/LEARNINGS.md):
the server context, `models.json` `contextWindow`, and `maxTokens` must
agree — a mismatch truncates edits mid-write. Constraints taught me more
than any single model upgrade.

## Architecture

```mermaid
flowchart LR
    subgraph Frontend["React + TypeScript · Vite · MUI"]
        UI["Dashboard · Students · Classes<br/>Attendance · Grades · Instructors"]
    end
    subgraph Backend[".NET 10 · ASP.NET Core · EF Core"]
        API["StudentCrm.Api<br/>(controllers, JWT)"]
        APP["StudentCrm.Application<br/>(business logic, DTOs)"]
        DOM["StudentCrm.Domain<br/>(entities, domain rules)"]
        INF["StudentCrm.Infrastructure<br/>(EF Core, repositories)"]
    end
    DB[("PostgreSQL 17")]
    UI -->|/api proxy| API --> APP --> DOM
    APP --> INF --> DB
```

Layout:

```
StudentCRM/
├── Backend/            # .NET 10 API — see Backend/README.md
│   ├── StudentCrm.Api            # Controllers / endpoints
│   ├── StudentCrm.Application    # Business logic, DTOs, interfaces
│   ├── StudentCrm.Domain         # Entities and domain rules
│   ├── StudentCrm.Infrastructure # EF Core, repositories, auth
│   └── tests/                  # MSTest unit + integration tests
└── FrontEnd/           # React + Vite + MUI
    └── src/            # Pages, auth, API client
```

## Quick start

Everything runs from the root with Docker:

```bash
cp .env.example .env   # optional: set JWT_SECRET
docker compose up --build
```

- Frontend: http://localhost:5173
- API: http://localhost:8090 — Swagger at http://localhost:8090/swagger
- PostgreSQL: `localhost:5432` (database `studentcrm`, seeded automatically)

Local alternatives (no Docker):

```bash
cd Backend/StudentCrm.Api
dotnet run        # http://localhost:5039, Swagger at /swagger

cd FrontEnd
npm install
npm run dev       # http://localhost:5173
```

The dev server proxies `/api` to the backend (default: the Docker API on
`localhost:8090`; override with `VITE_API_PROXY_TARGET` in `.env.local` —
see [`FrontEnd/.env.example`](FrontEnd/.env.example)).

### Development seed users

Seeded on startup for local development only — change these passwords:

| Username | Password | Role |
|----------|----------|------|
| `admin` | `Admin123!` | Admin |
| `sarah.mitchell` | `Password123!` | Instructor |
| `alice.johnson` | `Password123!` | Student |

## How I built it, step by step

1. **Scaffold** — `dotnet new` for the clean-architecture solution and
   project references.
2. **Domain first** — entities one file at a time (AcademicYear,
   GradeLevel, Instructor, ClassSection, Enrollment, AttendanceRecord,
   GradeEntry), each under 150 lines.
3. **Persistence** — EF Core + Npgsql `AppDbContext`, unique indexes,
   cascade behaviours.
4. **Business rules** — enrollment capacity, the 75% attendance
   threshold, promotion policy, instructor schedule conflicts — one rule
   set per prompt.
5. **Endpoints** — one bounded prompt per resource (Instructors, Classes,
   Attendance bulk marking, Grades, Promotion).
6. **Tests** — `dotnet test` after each rule set; fix failures before
   moving on.

The working notes behind this — model experiments, prompts, and commands —
are kept in `Backend/AI.txt`, `Backend/AI 2.txt`, `Backend/AI prompts.txt`,
and `Backend/AI commands`. They are my lab notebook: questions recorded
before I understood them, then re-read.

## Honest limits — what is *not* here yet

- **MCP and LangChain** are the next phase, not implemented in this repo.
  The Pi harness patterns transfer, but no MCP server or LangChain agent
  exists here.
- This is a learning project: it is meant to run locally, not to be a
  hardened production deployment (see the dev-only seed passwords above).
- The local-AI setup is tuned for one 12 GB GPU; other hardware will
  need different flags.

## Further reading

- [`Backend/README.md`](Backend/README.md) — architecture, features, auth,
  and how to reproduce the local AI setup (Basalt / Pi / llama.cpp)
- [`Backend/BACKEND_STARTUP.md`](Backend/BACKEND_STARTUP.md) — running the
  backend with Docker or locally
- [`Backend/LEARNINGS.md`](Backend/LEARNINGS.md) — retrospective on
  quantization, MoE offloading, and Pi auto-compaction
- [`Backend/PI_COMMANDS.md`](Backend/PI_COMMANDS.md) — the commands used:
  Pi configuration, inference servers, .NET, Docker
