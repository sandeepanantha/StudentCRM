# StudentCRM

A full-stack Student CRM — and a demonstration that a complete application
can be built end-to-end with locally hosted AI models, driven through a
coding-agent harness, on modest consumer hardware.

## Purpose

StudentCRM manages the day-to-day operations of a school / training
programme:

- **Instructors** — create, view, update, and delete instructor records
- **Class sections** — schedule classes, assign instructors, enroll students
- **Enrollments** — capacity limits, duplicate-enrollment and prerequisite checks
- **Attendance** — record attendance, including bulk daily marking; flag
  students below the 75% attendance threshold as at-risk
- **Grades** — record and query grade entries
- **Promotion** — advance students to the next grade level, or mark them
  graduated at the final level
- **Authentication** — JWT login/register (PBKDF2-SHA256 password hashes),
  with Admin / Instructor / Student roles

The point of the effort is twofold: a working Student CRM, and proof that
local models can do real agentic coding — scaffolding, domain rules,
persistence, endpoints, tests, and a frontend — without relying on a cloud
model for everyday work.

## How this was built

Built with **Pi (pi.dev)** as the coding-agent harness, running locally
hosted models:

- **Qwen4** (`Qwen4-35B-A3B`, NVFP4) served by **Basalt** — a
  performance-focused CUDA 13 fork of the Strata inference engine, tuned
  for Blackwell (RTX 50-series) GPUs
- **Muse Glimpse**, also hosted locally

Hardware: NVIDIA RTX 5070 (12 GB VRAM) + 32 GB system RAM.

### The journey: `ollama → llama.cpp → basalt`

This was not a single-model build. The working notes in
`Backend/AI*.txt` record an iterative search for a local setup fast and
reliable enough for multi-file agentic coding on a 12 GB GPU:

- **Ollama** — the starting point, with `bonsai-2:27b` and
  `qwen2.5-coder:14b` (also tried through Aider, and via OpenRouter as a
  gateway to frontier models). Ollama's blind layer-splitting put whole
  transformer blocks on the CPU, and its hidden 4K context / output caps
  truncated file writes mid-JSON.
- **llama.cpp** — much faster and more reliable for MoE models, via
  selective expert offloading (`--cpu-moe` / `--n-cpu-moe`): keep the
  attention layers and KV cache in VRAM, park inactive experts in system
  RAM. `Qwen3-Coder-30B-A3B-Instruct` (Q4_K_M) was the reliable file-writing
  model here, with Flash Attention and q8_0 KV cache quantization.
- **Basalt** — the final, fastest setup, serving **Qwen4-35B-A3B**.

The harness itself evolved too: `Cline → Kilo → Aider → Pi.dev`. Pi won
because it keeps system prompts lean — see below.

### Agent = Model + Harness

The notes frame the work as: **agent = model + harness**, where the
harness is memory, context, tools, system prompt, skills, and subagents.
Pi was configured with a lean `~/.pi/agent/APPEND_SYSTEM.md` and
`AGENTS.md` (sub-1,000-token footprint, ~150-line files), plus extensions
`pi-web-access`, `pi-subagents-lite`, and a memory extension — instead of
heavy IDE extensions that inject 10,000–15,000 tokens of instructions on
every turn and force the GPU to re-process them. Codebase indexing was
built into Pi with `/cbstatus`, `/cbindex`, and `/cbrouter enforce`
(prioritise the index over broad file reads), with `/compact` / `/clear`
between steps.

### Four bottlenecks that had to be tuned together

1. **Selective MoE offloading** — `--n-cpu-moe` / `--cpu-moe` instead of
   Ollama's blind layer splitting: attention and active KV cache stay on
   the RTX 5070, inactive experts live in 32 GB system RAM.
2. **Hidden context and output caps** — raise `-c` and match Pi's
   `contextWindow` / `maxTokens` in `models.json` (32K–131K in the notes);
   otherwise agents truncate mid-write.
3. **Thinking models spinning in loops** — reasoning models burn output
   tokens arguing in `<think>` tags before writing code. A non-thinking
   instruct model with `reasoning: false` puts 100% of tokens into tool
   calls.
4. **Lean harness overhead** — Pi's small prompt footprint plus the
   150-line file rule keeps prefill nearly instantaneous on the local GPU.

When responses still truncated: `finish_reason: length` means the server
hit `n_predict`/`maxTokens` or filled `-c` — raise both; a broken JSON with
`finish_reason: stop` means the model looped — use `--repeat-penalty 1.05`,
Flash Attention, and q8_0 KV quantization.

### The prompting method

`Backend/AI prompts.txt` is the build script: feed Pi **small, bounded
prompts sequentially** so it writes files immediately instead of looping,
one file at a time, each under ~150 lines:

1. **Scaffold** — `dotnet new sln` + class libraries + web API, wire
   project references, remove boilerplate.
2. **Domain first** — entities one at a time (`AcademicYear`, `GradeLevel`,
   `Instructor`, `ClassSection`, `Enrollment`, `AttendanceRecord`,
   `GradeEntry`).
3. **Persistence** — EF Core + Npgsql `AppDbContext`, unique indexes,
   PostgreSQL cascade behaviours.
4. **Business rules, one set at a time** — enrollment capacity / duplicate
   and prerequisite checks; attendance percentage with the 75% `AtRisk`
   threshold; weighted grades (weights ≤ 100%, scores within `MaxPoints`,
   promotion at ≥ 60% with no `AtRisk` flag); instructor schedule conflicts
   and a 5-class teaching cap.
5. **Endpoints** — one resource per prompt (Instructors, Classes,
   Attendance bulk marking, Grades, promotion), then `dotnet build`.
6. **Tests** — xUnit tests per rule set, run `dotnet test` and fix failures
   before moving on.

### Hybrid workflow

The local model was the daily driver (~170 tok/s on Basalt). A frontier /
cloud model was used only sparingly:

1. **Planning** — let a frontier model write the architectural plan or
   `AGENTS.md` spec, then switch back to local Qwen4 to execute the edits.
2. **Breaking a stubborn loop** — if the local model fails twice on the
   same bug or test failure, escalate that single turn, then return to
   local.

The full reproduction guide — Basalt setup, Pi configuration, the
llama.cpp / Qwen3-Coder alternative, and the bounded prompting workflow —
is in [`Backend/README.md`](Backend/README.md). The raw working notes
behind this section are preserved in `Backend/AI.txt`, `Backend/AI 2.txt`,
`Backend/AI prompts.txt`, and `Backend/AI commands`.

## Stack

| Area | Technology |
|---|---|
| Backend | .NET 10, ASP.NET Core Web API, EF Core + Npgsql |
| Database | PostgreSQL 17 |
| Frontend | React 18 + TypeScript, Vite, MUI |
| Architecture | Clean architecture: `Api` → `Application` → `Domain`, `Infrastructure` |
| Deployment | Docker Compose (API + Postgres + seed) |

## Layout

```
StudentCRM/
├── Backend/          # .NET 10 API — see Backend/README.md
│   ├── StudentCrm.Api          # Controllers / endpoints
│   ├── StudentCrm.Application  # Business logic, DTOs, interfaces
│   ├── StudentCrm.Domain       # Entities and domain rules
│   └── StudentCrm.Infrastructure # EF Core, repositories, auth
└── FrontEnd/         # React + Vite + MUI
    └── src/          # Pages: Dashboard, Students, Classes, Attendance, Grades, ...
```

## Quick start

### Backend (Docker — recommended)

```bash
cd Backend
docker-compose up --build
```

- API: http://localhost:8090
- Swagger: http://localhost:8090/swagger
- PostgreSQL (`studentcrm`) is started and seeded automatically.

Local alternative (requires .NET 10 SDK and a running PostgreSQL):

```bash
cd Backend/StudentCrm.Api
dotnet run        # http://localhost:5039, Swagger at /swagger
```

See [`Backend/BACKEND_STARTUP.md`](Backend/BACKEND_STARTUP.md) for details.

### Frontend

```bash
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

## Further reading

- [`Backend/README.md`](Backend/README.md) — architecture, features, auth,
  and how to reproduce the local AI setup (Basalt / Pi / Qwen4)
- [`Backend/BACKEND_STARTUP.md`](Backend/BACKEND_STARTUP.md) — running the
  backend with Docker or locally
- [`Backend/AI.txt`](Backend/AI.txt), [`Backend/AI 2.txt`](Backend/AI 2.txt),
  [`Backend/AI prompts.txt`](Backend/AI prompts.txt), and
  [`Backend/AI commands`](Backend/AI commands) — the working notes behind
  the local-AI build: model/harness experiments, prompts, and commands
