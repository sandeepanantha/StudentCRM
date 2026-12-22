# Basalt — Muse Glimmer redo (from scratch, just in case)

> **Preserve the existing Qwen4 flow.** Do not replace `C:\Tools\basalt\basalt_config.json`
> (alias `qwen4`, port 8080) or `pi --provider basalt --model qwen4`. Glimmer gets its
> own config, model pack, and `pi` entry alongside it.

Goal: run **Muse Glimmer 1.5 30B STQ 2.00bpw-Attn2.50** on a Blackwell RTX 5070
(12 GiB VRAM, 31 GiB RAM) via provider `basalt`, optimized for a single coding-agent
session, with `basalt doctor` as the preflight gate before every serve.

One-command redo (idempotent, safe to re-run; preserves Qwen4):

```powershell
powershell -ExecutionPolicy Bypass -File .\redo-basalt-glimmer.ps1
# add -ConfigurePi to also merge the Glimmer entry into ~/.pi/agent/models.json
```

Manual redo below mirrors the script step-by-step.

## 1. Download + install the NVIDIA CUDA SDK — the effort that breaks everything

`basalt doctor` refuses to serve without: NVIDIA driver for **CUDA 13**, a
**Blackwell GPU** (RTX 5070), and **cuBLAS**.

1. CUDA Toolkit Archive: <https://developer.nvidia.com/cuda-toolkit-archive>
2. Select **CUDA 13.5.1, Windows x86_64** and save as:
   `C:\Users\<you>\Downloads\cuda_13.5.1_windows_x86_64.exe` (~2.7 GiB).
   Current machine: `C:\Users\lavis\Downloads\cuda_13.5.1_windows_x86_64.exe`.
3. Install: `.\cuda_13.5.1_windows_x86_64.exe -silent`
4. Installed at `C:\Program Files\NVIDIA GPU Computing Toolkit\CUDA\v13.5`.
   Set `CUDA_PATH` to that path and add its `bin` to `PATH` permanently.
5. Verify: `nvcc --version` (must report CUDA 13.5.1), `nvidia-smi` (RTX 5070).

> ⚠️ Do **not** use the older `cudart-llama-bin-win-cuda-12.4` runtime in
> Downloads. Basalt requires CUDA 13; a 12.4 runtime fails `doctor`.

## 2. Build Basalt

Needs a C++ toolchain + `nvcc` from CUDA 13.5 (or newer). The release preset
uses the newest Visual Studio installed, with its CUDA toolkit.

Prerequisites: **Visual Studio** (MSVC), **CMake**, **uv** (`winget install astral-sh.uv`).
Ninja optional (VS generator is used by the Windows release preset).

```powershell
git clone https://github.com/jesdga95/basalt C:\Tools\basalt-main
cd C:\Tools\basalt-main
cmake --workflow --preset release   # configures build/, builds into bin/, sets up .venv
```

Produces `C:\Tools\basalt-main\bin\basalt.exe` and
`C:\Tools\basalt-main\.venv\Scripts\python.exe`. If `bin\basalt.exe` already
exists and is current, skip the build (`-SkipBuild`); `doctor` catches a stale one.

## 3. Download the Glimmer model pack (optimized for 12 GiB)

The 2.00bpw-Attn2.50 STQ tier is the 12 GiB all-in pack (10.93 GiB, + DFlash 2
drafter + vision + 128K KV). The 3.50/3.00 tiers need 24 GB / 2×16 GB.

```powershell
cd C:\Tools\basalt-main
uv tool run --from huggingface-hub hf download florian862-art/Muse-Glimmer-1.5-30B-STQ-Basalt `
  "Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50.basalt" --local-dir "C:\Tools\basalt-main\models"
```

Expected: `C:\Tools\basalt-main\models\Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50.basalt`

> Alternative (17.98 GiB NVFP4 pack, needs 24 GB+): `jesdga/Muse-Glimmer-1.5-Basalt`
> → `Muse-Glimmer-1.5-30B-NVFP4.basalt`. Do not use it on the 12 GiB 5070.

## 4. Optimized Glimmer config

Copy repo-root `basalt-glimmer-config.json` to `C:\Tools\basalt-main\basalt-glimmer-config.json`.

- `kv: int8` — preferred over `nvfp4` to preserve STQ fidelity (~0.31 GiB @ 32K, ~0.95 GiB @ 128K)
- `max-context: 131072` (128K), `max-running: 1` (one coding-agent session)
- `spec: 16` — DFlash 2 drafter (default with a drafter pack; greedy output is target-exact)
- `vision: dynamic` — vision tower staged in pinned host RAM, 0 GiB idle VRAM
- `vram-reserve-mib: 300` — documented value for this tier
- `reasoning-effort: medium`, `reasoning-budget-tokens: 4096`, `answer-room: auto`,
  `thinking-max-codeblocks: 4` — same shape as Qwen4
- alias `Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50`, port `8080` (same as Qwen4;
  run only one of the two servers at a time)

```json
{
  "version": 2,
  "models": [{
    "model": "models/Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50.basalt",
    "alias": "Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50",
    "gpu": 0, "kv": "int8", "max-context": 131072, "max-running": 1,
    "spec": 16, "vision": "dynamic", "vram-reserve-mib": 300,
    "reasoning-effort": "medium", "reasoning-budget-tokens": 4096,
    "answer-room": "auto", "thinking-max-codeblocks": 4
  }],
  "server": { "host": "127.0.0.1", "port": 8080 }
}
```

## 5. Preflight: `basalt doctor` (always before serving)

```powershell
cd C:\Tools\basalt-main
.\bin\basalt.exe doctor --config basalt-glimmer-config.json
```

Checks NVIDIA driver (CUDA 13), Blackwell GPU, cuBLAS, Python env vs `uv.lock`,
model files, and port. Exit 1 with one error line + fix if any check fails;
exit 0 when ready. `basalt serve` runs these checks first and stops if one fails.

## 6. Serve + run pi

```powershell
cd C:\Tools\basalt-main
.\bin\basalt.exe serve --config basalt-glimmer-config.json
```

In another terminal:

```powershell
pi --provider basalt --model Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50
```

Add the Glimmer entry to `~/.pi/agent/models.json` under the existing `basalt`
provider (keep `qwen4`; add alongside). The script's `-ConfigurePi` switch merges
this idempotently:

```json
{
  "id": "Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50",
  "name": "Muse Glimmer 1.5 30B STQ 2.00bpw-Attn2.50 (Local Basalt)",
  "reasoning": true, "input": ["text", "image", "video"],
  "cost": { "input": 0, "output": 0, "cacheRead": 0, "cacheWrite": 0 },
  "contextWindow": 131072, "maxTokens": 32768
}
```

## 7. Troubleshooting

| Symptom | Fix |
| --- | --- |
| `doctor`: CUDA/driver/cuBLAS error | Re-do §1: CUDA 13.5.1 installed, `CUDA_PATH` set, `nvcc --version` reports 13.5.1 |
| `doctor`: Python env mismatch | Re-run `cmake --workflow --preset release` |
| Port 8080 in use | Stop the Qwen4 server first — one Basalt server at a time on 8080 |
| Model missing | Re-run §3; verify `models\Muse-Glimmer-1.5-30B-STQ-2.00bpw-Attn2.50.basalt` exists |
| OOM at 128K | Lower `max-context` to 65536 or raise `vram-reserve-mib` — `doctor` prints the fitting number |
