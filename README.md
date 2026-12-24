# StudentCRM — Building It with Local AI

StudentCRM is a full-stack application for managing the day-to-day work of a
school / training programme: instructors, class sections, enrollments,
attendance, grades, and student promotion, with user authentication.

I already knew the backend and frontend stack used here. What I was
learning by building this app was working with local AI models through
the Pi coding-agent harness — one bounded step at a time, all local, with
no cloud / frontier models. This README is therefore both the project
overview and a record of what I learned about AI along the way.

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

I already knew the backend and frontend stack used here, so this section
is only about the AI side: learning to run useful local models on a
consumer GPU (RTX 5070, 12 GB VRAM, 32 GB RAM, Windows) and drive them
with Pi (`pi.dev`) — all local, no cloud / frontier models used for
planning, coding, or debugging.

> **The payoff: Glimmer on Basalt — fast *and* reliable.** On my PC
> (Legion 5, RTX 5070 with 12 GB VRAM + 32 GB RAM), `Muse-Glimmer-1.5`
> on Basalt is the first setup that felt like a reliable agent instead
> of a fast-but-fragile one. The 11 GB pack fits the card
> (`--kv nvfp4 --max-context 40960 --fit-max-tokens --spec 16`, DFlash 2
> drafter, single slot), and with `PI_REASONING_LEVEL=low` its tokens go
> into tool calls instead of thinking loops — so edits land complete,
> instead of truncating mid-JSON like Bonsai did. That combination —
> fast on Basalt, dependable as an agent — is what made the rest of
> the build predictable.

### 1. Fast tokens ≠ a reliable agent

The starting point was `bonsai-2:27b` via Ollama (also tried via Aider).
It generated tokens fast, but that did not make it useful for multi-file
agent work:

- **Thinking loops:** reasoning models burned thousands of output tokens
  in `<think>` blocks before writing code. Hiding the blocks only hid
  them — they still cost tokens.
- **Hidden context limits:** Ollama silently defaults to a 4,096-token
  context, and harnesses clamp output to 4K–16K. `finish_reason: length`
  meant `maxTokens` / `-c` was hit; `stop` with broken JSON meant the
  model looped or stopped early.
- **Low-bit quantization:** squeezing a 27B model into 12 GB with
  Q2_0 (~2.5 bits/param) degraded coding and tool-calling reliability,
  and blind layer-splitting put attention on slow PCIe.

Lesson: a non-thinking instruct model (`reasoning: false`) puts 100% of
tokens into tool calls instead of thinking. Speed alone is not usefulness.

### 2. Make the hardware work harder, not the model bigger

The fix was placement, not scale — fit a 30B+ MoE model into 12 GB by
keeping only what changes every token on the GPU:

| Stage | What I learned |
|---|---|
| **llama.cpp** (`Qwen3-Coder-30B-A3B-Instruct`, Q4_K_M) | Selective MoE offloading (`--cpu-moe` / `--n-cpu-moe`, `-ngl 99`): attention layers, shared experts and the KV cache stay in VRAM; inactive routed experts park in system RAM. Flash Attention + q8_0 KV cache, `-c 131072`. |
| **Basalt** (CUDA 13, Blackwell) | Fastest *and* most reliable agent setup on this PC. First `Qwen4-35B-A3B` (NVFP4, int8 KV cache), then **Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50** (NVFP4 KV cache, DFlash 2 drafter, 11 GB pack). The card, not the model, is the limit. |

Mental model learned along the way: parameters are learned numbers;
embeddings are only the token→vector lookup table; the **context window
is the KV cache** — tokens saved for attention. Attention's Q/K/V
matrices are what make isolated embeddings understand context.

### 3. Pi auto-compaction: three numbers must agree

Auto-compaction only works if the server, `models.json`, and the harness
all agree. The recurring bug was a mismatch:

```
server -c / --max-context   ← what the engine actually allows
models.json contextWindow   ← when Pi compacts (≈75% of the window)
models.json maxTokens      ← cap per response / edit tool call
```

Ollama's 4K default and the later 65,536 / 40,960 settings all broke
edits mid-write until the three were aligned. Diagnose, don't guess:
`length` → raise `-c` + `maxTokens`; `stop` + broken JSON → loop →
repeat-penalty, Flash Attention, q8_0 KV.

### 4. Constraints taught me more than any model upgrade

- **Small files, one at a time:** every file under 150 lines, one bounded
  prompt per step — a single edit stays well under `maxTokens` and never
  mid-JSON.
- **Manual hygiene:** `/compact` and `/clear` between steps, not only
  when Pi auto-compacts; lean harness (sub-1,000-token footprint,
  codebase index instead of broad file reads); `PI_REASONING_LEVEL=low`.
- **Failure-driven iteration:** every truncation or overflow became a
  diagnostic (`finish_reason`, `-c`, `maxTokens`, KV precision), not a
  retry with a bigger prompt.
- **Keep the experiments in writing:** `Backend/AI.txt`, `AI 2.txt`,
  and `Backend/PI_COMMANDS.md` are the lab notebook — commands and
  Q&A recorded before they were understood, then re-read.

The full retrospective is in [`Backend/LEARNINGS.md`](Backend/LEARNINGS.md).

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

## Local AWS (Floci), Kubernetes & Anomaly Detection

### 1. Local stack (Docker Compose)
```bash
cp .env.example .env
docker compose up --build        # frontend :5173, api :8090, postgres :5432
```

### 2. Kubernetes (Floci + backend + log-agent)
```bash
kubectl apply -f k8s/namespace.yaml
kubectl apply -f k8s/floci.yaml        # floci/floci:latest on :4566
kubectl apply -f k8s/backend.yaml      # postgres + backend (app=backend), AWS_ENDPOINT_URL=http://floci:4566
kubectl apply -f k8s/frontend.yaml
kubectl apply -f k8s/agent.yaml        # RBAC (pods, pods/log) + log-agent Deployment
docker build -t studentcrm/log-agent:latest k8s-log-agent/
docker build -t studentcrm/backend:latest Backend/
```

### 3. Floci bootstrap (S3 bucket + DynamoDB table)
```bash
bash scripts/floci_bootstrap.sh   # AWS_ENDPOINT_URL=http://localhost:4566, dummy keys, us-east-1
```

### 4. Structured auth logs
Every `POST /api/auth/login` writes one single-line JSON object to stdout:
`timestamp`, `service="backend"`, `event`, `username`, `user_id`, `source_ip`
(first `X-Forwarded-For` entry, else `RemoteIpAddress`), `user_agent`,
`failure_reason` (`invalid_password` / `unknown_user` / `account_locked` / `null`),
`request_id`. Passwords/tokens are never logged. Check with:
```bash
docker logs api | grep auth.login
kubectl logs -l app=backend -n studentcrm | grep auth.login
```

### 5. Anomaly-detection agent (`k8s-log-agent/`)
Polls backend pods (`app=backend`) with `read_namespaced_pod_log`, rule-based
pre-filter (≥5 failures / IP or user in 5 min, password spraying, success after
failures, unusual hours, IP/User-Agent shifts), then LLM triage via
`LLM_BASE_URL` / `LLM_API_KEY` / `LLM_MODEL` (OpenAI-compatible). Alerts for
medium/high/critical go by SMTP (`SMTP_HOST`, `SMTP_PORT`, `SMTP_USER`,
`SMTP_PASS`, `ALERT_TO_EMAIL`) or SES when `SES_ENABLED=true`. Cooldown per
`(attack_pattern, source_ip, username)` prevents duplicate alerts.

### 6. End-to-end simulation
```bash
python scripts/simulate_anomalies.py   # normal login, brute force, credential stuffing
```
