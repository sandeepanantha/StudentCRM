# Commands Used — Pi + Local Models + .NET Backend

This file is the single record of the commands used to build this backend
with **Pi (pi.dev)** and locally hosted models. It also documents the
Pi configuration files copied into this repo (see §1).

Sources for this list: `AI.txt`, `AI 2.txt`, `AI prompts.txt`,
`AI commands`, `README.md`, `BACKEND_STARTUP.md`, and the
`basalt Startup.txt` / `llama Startup.txt` notes at the repo root.
History/progression used: `ollama → llama.cpp → basalt` (Basalt was
fastest), harness: `Cline → Kilo → Aider → Pi.dev`.

> Hardware used: NVIDIA RTX 5070 (12 GB VRAM) + 32 GB system RAM,
> Windows, Pi `1.11.0`.

---

## 1. Pi configuration files kept in this repo

The live Pi config on the development machine lives in
`~/.pi/agent/` (`C:\Users\lavis\.pi\agent\` on Windows). Copies of the
two files that define the setup were copied — **not moved** — into
this repo so the setup can be reproduced on another machine:

| Repo file | Live original | What it is |
|---|---|---|
| [`pi-config/models.json`](./pi-config/models.json) | `~/.pi/agent/models.json` | Provider / model registry. Current snapshot: one provider, `basalt`, serving `qwen4` (`Qwen4 35B-A3B`, `contextWindow: 65536`, `maxTokens: 32768`, `baseUrl: http://localhost:8080/v1`). |
| [`pi-config/settings.json`](./pi-config/settings.json) | `~/.pi/agent/settings.json` | Pi user settings: Pi `1.11.0`, installed packages (`npm:@ollama/pi`, `npm:pi-ollama`, `npm:opencode-codebase-index`, `npm:pi-codebase-router`), `hideThinkingBlock: false`. |

Notes:

- These are **snapshots**, not live config. Editing the files in
  `pi-config/` does nothing until they are copied back to
  `~/.pi/agent/`. The live files are what Pi actually reads.
- The current `settings.json` has **no** `defaultProvider` /
  `defaultModel` — those were examples in the notes; the provider and
  model are passed on the `pi` command line instead (see §2).
- The current `models.json` has **only** the `basalt` provider. The
  `llama-cpp` provider shown in §3 is the historical alternative from
  the notes; add it back if you switch to llama.cpp.
- `apiKey: "basalt-local"` is a local placeholder for the Basalt
  server, not a real secret. No secrets are in either file.
- **Not copied:** `auth.json`, `models-store.json` (both empty `{}`),
  `sessions/`, `cache/`, `install/` — machine-specific, empty, or
  session state.

### How to restore the Pi config on a new machine

```powershell
# PowerShell (from this Backend folder)
Copy-Item .\pi-config\models.json   "$env:USERPROFILE\.pi\agent\models.json"
Copy-Item .\pi-config\settings.json "$env:USERPROFILE\.pi\agent\settings.json"
```

```bash
# Command prompt / Git Bash
cp pi-config/models.json   ~/.pi/agent/models.json
cp pi-config/settings.json ~/.pi/agent/settings.json
```

Backup the live files first if they already exist, and restart Pi
(or `/reload`) after copying.

### How to edit the live Pi config

Run `code` from the **command prompt, not PowerShell**:

```powershell
code ~/.pi/agent/models.json
code ~/.pi/agent/settings.json
```

To tune a server, keep `contextWindow` / `maxTokens` in `models.json`
in sync with the server's context (`-c` for llama.cpp, see §3).

---

## 2. Pi (harness) commands

### Start Pi

```powershell
# Basalt (current: Muse Glimmer 1.5)
pi --provider basalt --model Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50
# Live session env also sets PI_MODEL=Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50, PI_PROVIDER=basalt, PI_REASONING_LEVEL=low

# Basalt (earlier: Qwen4)
pi --provider basalt --model qwen4

# Ollama (earlier stage)
pi --provider ollama --model bonsai-2:27b --thinking low
pi --provider ollama --model bonsai-2:27b --thinking medium

# llama.cpp (alternative stage)
pi --model llama-cpp/Qwen3-Coder-30B-A3B-Instruct
```

### In-session commands

| Command | Use |
|---|---|
| `/model` | Switch model (e.g. local → cloud frontier model for planning / stubborn bugs, then back). |
| `/compact` | Compact the conversation between steps. |
| `/clear` | Clear the conversation between steps. |
| `/reload` | Reload Pi / harness config. |
| `/cbstatus` | Verify codebase-index readiness (Ollama connection). |
| `/cbindex` | Build the initial codebase index. |
| `/cbrouter enforce` | Prioritise the index over broad file reads. |
| `Ctrl+O` | Expand / collapse tool output. |
| `Ctrl+T` | Show / hide thinking blocks. |

---

## 3. Inference servers

### Basalt (recommended)

**Current: Muse Glimmer 1.5** — from `C:\Tools\basalt-main` (direct `serve`, no config file):

```powershell
.\bin\basalt.exe serve .\models\Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50.basalt --gpu 0 --kv nvfp4 --max-running 1 --max-context 40960 --fit-max-tokens --spec 16 --vision off --vram-reserve-mib 128
```

Verified live via `GET http://localhost:8080/v1/status`: `model: Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50`, `loaded: true`, `context: 40960`, `kv: nvfp4`, `slots: 1`. `--spec 16` enables the DFlash 2 drafter (default for this pack). The pack is 11 GB in `C:\Tools\basalt-main\models\`.

**Earlier: Qwen4-35B-A3B** — from `C:\Tools\basalt`:

```powershell
# One-time model download
uv tool run --from huggingface-hub hf download jesdga/Qwen4-35B-A3B-Basalt Qwen4-35B-A3B-NVFP4.basalt --local-dir models

# Start the server
.\bin\basalt.exe serve --config basalt_config.json

# With thinking / reasoning support
.\bin\basalt.exe serve --config basalt_config.json --reasoning-budget-tokens 4096
```

Verify GPU availability:

```powershell
nvidia-smi
```

### llama.cpp (alternative: Qwen3-Coder 30B-A3B)

Install (note: the winget package ships the **Vulkan** backend, not CUDA):

```powershell
winget install llama.cpp
```

Full-context variant:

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

Smaller-context / expert-offload variant:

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

Historical `llama-cpp` provider for `~/.pi/agent/models.json` (see §1 —
not in the current snapshot):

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

### Ollama / Aider (earliest stage)

```powershell
aider --model ollama_chat/qwen2.5-coder:14b --edit-format whole --yes-always
aider --model ollama_chat/bonsai-2:27b --edit-format whole --yes-always --no-show-model-warnings
aider --model ollama_chat/bonsai-2:27b --editor-model ollama_chat/qwen2.5-coder:14b --editor-edit-format whole --yes-always
```

---

## 4. .NET commands

### Scaffold (from `AI prompts.txt`)

```bash
dotnet new sln -n StudentCrm
dotnet new classlib -n StudentCrm.Domain
dotnet new classlib -n StudentCrm.Application
dotnet new classlib -n StudentCrm.Infrastructure
dotnet new webapi -n StudentCrm.Api --use-controllers
# Then: add projects to the solution and wire references
#   Application -> Domain, Infrastructure -> Application,
#   Api -> Application & Infrastructure
# Delete default Class1.cs / WeatherForecast* files.
```

### Build, run, test

```bash
dotnet restore
dotnet build
dotnet test
dotnet watch run        # hot reload (from StudentCrm.Api)
cd StudentCrm.Api && dotnet run   # http://localhost:5039, /swagger
```

### EF Core

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate --project ./StudentCrm.Infrastructure
dotnet ef database update --project ./StudentCrm.Infrastructure
dotnet ef migrations add <MigrationName> --project StudentCrm.Infrastructure
```

---

## 5. Docker

```bash
docker-compose up --build   # API on http://localhost:8090, Swagger at /swagger
docker-compose down
```

`Dockerfile` runs (multi-stage, .NET 10 SDK → aspnet runtime):

```bash
dotnet publish StudentCrm.Api/StudentCrm.Api.csproj -c Release -o /app/publish
```

---

## 6. Database (PostgreSQL)

```bash
createdb studentcrm          # or via the reset scripts in
                             # StudentCrm.Infrastructure/Database/
./deploy.sh                  # Liquibase deployment (legacy flow)
./deploy-ef.sh               # EF Core deployment
./reset-db.sh                # reset the database
psql -U postgres -c "CREATE DATABASE studentcrm;"
```

The current flow uses EF Core (`EnsureCreated` on startup) — the
Liquibase `changelog.xml` is legacy.

---

## 7. Troubleshooting (from the notes)

- `finish_reason: length` → server hit `maxTokens` / `n_predict` or
  filled `-c`. Raise both `-c` and `maxTokens` in `models.json`.
- `finish_reason: stop` but broken JSON → model looped; use
  `--repeat-penalty 1.05`, Flash Attention (`-fa on`), and q8_0 KV
  cache (`--cache-type-k q8_0 --cache-type-v q8_0`).
- Use a non-thinking instruct model with `reasoning: false` for file
  edits, so tokens go to tool calls instead of `<think>` loops.
