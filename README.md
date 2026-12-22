# StudentCRM — Agentic Engineering, Built Locally

A full-stack Student CRM built end-to-end by an **agile agentic workflow**:
a local LLM agent, operating through a coding-agent harness, scaffolded
the domain, persistence, endpoints, tests, and frontend — on a 12 GB
consumer GPU, with frontier cloud models used only for planning and
stubborn escalations.

> **For hiring managers:** this is not a demo of a model name. It is
> evidence of an end-to-end agent workflow — hybrid local/cloud routing,
> validated multi-step tool calls, and deterministic build/test gates —
> producing a complete, working product.

## Outcomes

| Outcome | How it was proven |
|---|---|
| **Complete full-stack product, locally built** | .NET 10 API + PostgreSQL + React frontend, xUnit tests, and Docker Compose — generated and iterated entirely with local models on an RTX 5070 (12 GB VRAM, 32 GB RAM). |
| **Hybrid local/cloud routing by complexity** | Local quantized models were the daily driver (~170 tok/s reported on Basalt, zero per-token API cost for routine work). A frontier model was invoked only for architectural planning or after a local attempt failed twice — then work returned to local. |
| **Deterministic multi-step tool execution** | Every agent step was bounded to one file / one rule set and gated by `dotnet build` + `dotnet test` before moving on. No step was trusted without a passing build. |
| **Safe, schema-aware agent work** | A codebase index (`/cbstatus`, `/cbindex`, `/cbrouter enforce`) was used instead of broad file reads, so the agent read the relevant schema and rules before editing. |
| **Quantization + local inference, tuned by failure** | Ollama → llama.cpp → Basalt was an iterative search driven by truncation, context-cap, and MoE-placement failures — see [the journey](#the-journey-ollama--llamacpp--basalt) below. |

## The application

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

```mermaid
flowchart LR
    subgraph Agent["Agentic workflow (Pi harness)"]
        A["Local model<br/>(Basalt / llama.cpp / Ollama)"] --> B["Tool calls<br/>read · edit · bash"]
        B --> C["Schema / codebase index"]
        C --> D["dotnet build + dotnet test"]
        D -->|"pass"| B
        D -->|"fail twice"| E["Frontier model<br/>(planning / escalation only)"]
        E --> B
    end
    subgraph App["Full-stack product"]
        F["React + TypeScript<br/>Vite, MUI"] --> G["ASP.NET Core Web API<br/>.NET 10, EF Core"]
        G --> H["PostgreSQL 17"]
    end
    B --> F
    B --> G
```

## How the agent worked

The working principle was **agent = model + harness**: the model was only
half of the system. The other half was memory, context, tools, system
prompt, skills, and subagents — all kept deliberately lean.

1. **Bounded, sequential prompts.** One file at a time, each under ~150
   lines, so the agent wrote immediately instead of looping. Scaffold →
   domain entities → persistence → one business-rule set at a time →
   endpoints → tests.
2. **Tool calling with validation gates.** File edits were always followed
   by `dotnet build` / `dotnet test`; failures were fixed before the next
   prompt. A non-thinking instruct model (`reasoning: false`) put 100% of
   output tokens into tool calls instead of `<think>` loops.
3. **Context optimization.** Pi's sub-1,000-token system-prompt footprint
   and the codebase index replaced 10,000–15,000-token IDE extensions that
   forced the GPU to re-prefill every turn. `/compact` / `/clear` between
   steps kept prefill fast.
4. **Aligned context ceilings.** Server context, `models.json`
   `contextWindow`, and `maxTokens` were kept in sync — otherwise agents
   truncated mid-write (`finish_reason: length`).

## The journey: `ollama → llama.cpp → basalt`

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
- **Basalt** — the final, fastest setup, a CUDA 13 fork of the Strata
  inference engine tuned for Blackwell (RTX 50-series) GPUs. Current:
  **Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50** (NVFP4 KV cache,
  DFlash 2 drafter); earlier: **Qwen4-35B-A3B** (NVFP4, int8 KV cache).

The harness itself evolved too: `Cline → Kilo → Aider → Pi.dev`. Pi won
because it keeps system prompts lean.

### Hybrid routing, in practice

- **Routine work** (scaffolding, entities, rules, endpoints, tests):
  local model only.
- **Planning** — a frontier model wrote the architectural plan or
  `AGENTS.md` spec, then the local model executed the edits.
- **Breaking a stubborn loop** — if the local model failed twice on the
  same bug or test failure, that single turn was escalated to a frontier
  model, then work returned to local.

## Skills demonstrated

| Keyword | Demonstrated in this repo | Status |
|---|---|---|
| **Agentic Workflows** | Bounded multi-step agent loop with build/test gates and escalation policy | ✅ Demonstrated |
| **Tool Calling** | Pi harness tool calls (read / edit / bash) for file writes, builds, and tests | ✅ Demonstrated |
| **Local LLM Inference** | Ollama, llama.cpp, and Basalt (CUDA 13, Blackwell) serving quantized models locally | ✅ Demonstrated |
| **Quantization** | NVFP4, STQ 2.00 bpw, Q4_K_M, q8_0 KV cache, int8 KV cache, MoE expert offloading | ✅ Demonstrated |
| **Context Optimization** | Lean harness, codebase index, `/compact`, aligned `contextWindow` / `maxTokens` / server context | ✅ Demonstrated |
| **.NET** | .NET 10, ASP.NET Core, EF Core + Npgsql, clean architecture, xUnit | ✅ Demonstrated |
| **Python** | Python serving/conversion tooling around the inference engines (Basalt `serve.server`, `convert.py`) | ✅ Used in tooling |
| **Model Context Protocol (MCP)** | Tool-schema discipline and indexed codebase access, transferable to MCP servers; not yet implemented as a server | 🔜 Next phase |
| **LangChain** | Agent orchestration patterns transferable from the Pi harness; not used in this codebase | 🔜 Next phase |

> **Honesty note:** MCP and LangChain are not implemented in this repo —
> they are marked as the next phase. Everything marked ✅ is in the code,
> configs, or working notes above. A recruiter or interviewer can verify
> each claim against the files linked in [Further reading](#further-reading).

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
- [`Backend/LEARNINGS.md`](Backend/LEARNINGS.md) — retrospective on
  quantization, MoE offloading, and Pi auto-compaction
- [`Backend/PI_COMMANDS.md`](Backend/PI_COMMANDS.md) — the commands used:
  Pi configuration, inference servers, .NET, Docker
- [`Backend/AI.txt`](Backend/AI.txt), [`Backend/AI 2.txt`](Backend/AI 2.txt),
  [`Backend/AI prompts.txt`](Backend/AI prompts.txt), and
  [`Backend/AI commands`](Backend/AI commands) — the working notes behind
  the local-AI build: model/harness experiments, prompts, and commands
